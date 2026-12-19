using System; using System.Collections.Generic; using QuickStackStore;
int fails = 0;
void Check(string name, bool ok) { Console.WriteLine((ok ? "ok   " : "FAIL ") + name); if (!ok) fails++; }
var rej = new List<string>();
var r = CarryRuleParser.Parse("Sausages:3-5, ArrowWood:100 ,Hidromiel de salud menor : 2 - 4,, Bad, Zero:0, Rev:9-2, X:a-3, salchichas:1-2, SALCHICHAS:7", rej);
Check("range min/max", r["Sausages"].min == 3 && r["Sausages"].max == 5);
Check("single amount", r["ArrowWood"].min == 100 && r["ArrowWood"].max == 100);
Check("spaces and localized name", r["hidromiel de salud menor"].min == 2 && r["hidromiel de salud menor"].max == 4);
Check("reversed range is normalized", r["Rev"].min == 2 && r["Rev"].max == 9);
Check("case-insensitive, last entry wins", r["Salchichas"].max == 7 && r["Salchichas"].min == 7);
Check("rejected entries reported", rej.Count == 3 && rej.Contains("Bad") && rej.Contains("Zero:0") && rej.Contains("X:a-3"));
Check("rule count", r.Count == 5);
Check("empty text", CarryRuleParser.Parse("").Count == 0 && CarryRuleParser.Parse(null).Count == 0);
var z = CarryRuleParser.Parse("A:0-5");
Check("min of 0 becomes 1", z["A"].min == 1 && z["A"].max == 5);
var back = CarryRuleParser.Parse(CarryRuleParser.Serialize(r.Values));
Check("serialize round trip", back.Count == r.Count && back["Sausages"].min == 3 && back["Sausages"].max == 5 && back["ArrowWood"].max == 100);
Check("serialize format", CarryRuleParser.Serialize(CarryRuleParser.Parse("B:4-9,C:7").Values) == "B:4-9, C:7");
Environment.Exit(fails);
