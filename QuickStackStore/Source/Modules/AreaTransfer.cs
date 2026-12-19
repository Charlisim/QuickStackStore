using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace QuickStackStore
{
    /// <summary>
    /// Area quick stacking and restocking through the base game's own container handshake.
    ///
    /// Each nearby container is asked with the vanilla "RPC_RequestStack". Its current owner (modded or not)
    /// refuses if someone has it open or it is private, and otherwise hands ownership over before answering
    /// "RPC_StackResponse". Items only move once that answer arrives, so two players can never write the
    /// same container at once. This replaces claiming ownership locally without asking.
    /// </summary>
    internal static class AreaTransfer
    {
        internal enum Kind { QuickStack, Restock }

        private const string RequestStackRpc = "RPC_RequestStack";
        private const float ResponseTimeoutSeconds = 3f;
        private const float LateResponseIgnoreSeconds = 30f;

        private sealed class Session
        {
            internal Kind kind;
            internal readonly HashSet<Container> pending = new HashSet<Container>();
            internal readonly HashSet<Vector2i> partiallyFilledStacks = new HashSet<Vector2i>();
            internal int movedCount;
            internal int totalRestockableCount;
            internal bool dispatching;
        }

        private static Session current;

        // containers whose answer did not arrive before the timeout; a late answer must not fall through to the hold-to-stack logic
        private static readonly Dictionary<Container, float> abandoned = new Dictionary<Container, float>();

        internal static bool IsBusy => current != null;

        internal static void Begin(Kind kind, Player player, List<Container> containers, int alreadyMovedCount, HashSet<Vector2i> partiallyFilledStacks = null, int totalRestockableCount = 0)
        {
            if (current != null)
            {
                return;
            }

            var session = new Session
            {
                kind = kind,
                movedCount = alreadyMovedCount,
                totalRestockableCount = totalRestockableCount,
                dispatching = true
            };

            if (partiallyFilledStacks != null)
            {
                session.partiallyFilledStacks.UnionWith(partiallyFilledStacks);
            }

            current = session;

            long playerID = player.GetPlayerID();
            bool isSinglePlayer = AreaStackRestockHelper.IsTrueSingleplayer();

            foreach (Container container in containers)
            {
                if (!AreaStackRestockHelper.ShouldAffectNonOwnerContainer(container, playerID, isSinglePlayer))
                {
                    continue;
                }

                // add before invoking: when we already own the container the answer arrives synchronously
                session.pending.Add(container);
                container.m_nview.InvokeRPC(RequestStackRpc, playerID);
            }

            session.dispatching = false;

            if (session.pending.Count == 0)
            {
                Finish(session);
            }
            else
            {
                QuickStackStorePlugin.Instance.StartCoroutine(Timeout(session));
            }
        }

        /// <returns>true if the answer belonged to an area transfer and was consumed</returns>
        internal static bool TryHandleResponse(Container container, bool granted)
        {
            if (abandoned.TryGetValue(container, out float ignoreUntil))
            {
                abandoned.Remove(container);

                if (Time.realtimeSinceStartup < ignoreUntil)
                {
                    return true;
                }
            }

            Session session = current;

            if (session == null || !session.pending.Remove(container))
            {
                return false;
            }

            Player player = Player.m_localPlayer;

            if (granted && player && container && container.m_nview && container.m_nview.IsValid())
            {
                // the previous owner already assigned us, but that ZDO update can arrive after this answer
                if (!container.m_nview.IsOwner())
                {
                    container.m_nview.ClaimOwnership();
                }

                if (session.kind == Kind.QuickStack)
                {
                    session.movedCount += QuickStackModule.QuickStackIntoGrantedContainer(player, container);
                }
                else
                {
                    session.movedCount += RestockModule.RestockFromGrantedContainer(player, container, session.partiallyFilledStacks);
                }
            }

            if (!session.dispatching && session.pending.Count == 0)
            {
                Finish(session);
            }

            return true;
        }

        private static IEnumerator Timeout(Session session)
        {
            yield return new WaitForSecondsRealtime(ResponseTimeoutSeconds);

            if (current != session)
            {
                yield break;
            }

            float ignoreUntil = Time.realtimeSinceStartup + LateResponseIgnoreSeconds;

            foreach (Container container in session.pending)
            {
                if (container)
                {
                    abandoned[container] = ignoreUntil;
                }
            }

            Helper.Log($"Area transfer: {session.pending.Count} container/s did not answer in time", QSSConfig.DebugSeverity.Normal);

            session.pending.Clear();
            Finish(session);
        }

        private static void Finish(Session session)
        {
            if (current == session)
            {
                current = null;
            }

            Player player = Player.m_localPlayer;

            if (!player)
            {
                return;
            }

            if (session.kind == Kind.QuickStack)
            {
                QuickStackModule.ReportQuickStackResult(player, session.movedCount);
            }
            else
            {
                RestockModule.ReportRestockResult(player, session.movedCount, session.partiallyFilledStacks.Count, session.totalRestockableCount);
            }
        }
    }
}
