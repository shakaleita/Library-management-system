using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var c=new Circulation();c.Register("B1");var day=new DateOnly(2027,1,1);var l=c.Borrow("B1","M1",day,7);Reject(()=>c.Borrow("b1","M2",day,7));Check(c.Overdue(day.AddDays(7)).Count==0);Check(c.Overdue(day.AddDays(8)).Count==1);Reject(()=>c.Return(l.Id,day.AddDays(-1)));c.Return(l.Id,day.AddDays(8));Check(c.Overdue(day.AddDays(9)).Count==0);Reject(()=>c.Return(l.Id,day.AddDays(9)));c.Borrow("B1","M2",day.AddDays(9),7);
Console.WriteLine($"PASS: {passed} domain assertions");
