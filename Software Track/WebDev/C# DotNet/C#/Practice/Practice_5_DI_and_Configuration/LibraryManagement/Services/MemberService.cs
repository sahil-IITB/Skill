public class MemberService
{
    private readonly List<Member> _members = new()
    {
        new Member { MemberID = 101, Name = "Sahil", Email = "sahil@example.com" },
        new Member { MemberID = 102, Name = "Rahul", Email = "rahul@example.com" },
        new Member { MemberID = 103, Name = "Priya", Email = "priya@example.com" },
        new Member { MemberID = 104, Name = "Aman", Email = "aman@example.com" },
        new Member { MemberID = 105, Name = "Sneha", Email = "sneha@example.com" }
    };

    public bool checkMember(int memberID)
    {
        var member = _members.Find(m => m.MemberID == memberID);
        if(member == null) {
            Console.WriteLine("Member does not exist");
            return false;
        }
        Console.WriteLine("Member Found");
        return true;
    }


}