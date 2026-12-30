namespace DS9.Domain;

public sealed record Loan(Guid Id,string CopyId,string MemberId,DateOnly Borrowed,DateOnly Due,DateOnly? Returned);
public sealed class Circulation {
 private readonly object gate=new();
 private readonly HashSet<string> copies=new(StringComparer.OrdinalIgnoreCase);
 private readonly Dictionary<Guid,Loan> loans=new();
 public void Register(string copy){ArgumentException.ThrowIfNullOrWhiteSpace(copy);lock(gate)if(!copies.Add(copy.Trim()))throw new InvalidOperationException("Duplicate copy");}
 public Loan Borrow(string copy,string member,DateOnly date,int days){
  ArgumentException.ThrowIfNullOrWhiteSpace(copy);ArgumentException.ThrowIfNullOrWhiteSpace(member);
  if(days is <1 or >90)throw new ArgumentOutOfRangeException(nameof(days));copy=copy.Trim();member=member.Trim();
  lock(gate){
   if(!copies.Contains(copy)||loans.Values.Any(l=>l.Returned is null&&StringComparer.OrdinalIgnoreCase.Equals(l.CopyId,copy)))throw new InvalidOperationException("Copy unavailable");
   var l=new Loan(Guid.NewGuid(),copy,member,date,date.AddDays(days),null);loans.Add(l.Id,l);return l;
  }
 }
 public void Return(Guid id,DateOnly date){lock(gate){if(!loans.TryGetValue(id,out var l)||l.Returned is not null||date<l.Borrowed)throw new InvalidOperationException("Invalid return");loans[id]=l with{Returned=date};}}
 public IReadOnlyList<Loan> Overdue(DateOnly today){lock(gate)return loans.Values.Where(l=>l.Returned is null&&l.Due<today).OrderBy(l=>l.Due).ToArray();}
}
