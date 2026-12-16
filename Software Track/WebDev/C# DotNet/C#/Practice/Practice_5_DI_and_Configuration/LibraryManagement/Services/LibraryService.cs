public class LibraryService
{
    private readonly BookService _bookService;
    private readonly MemberService _memberService;
    private readonly NotificationService _notificationService;
    public LibraryService(
        BookService bookService,
        MemberService memberService,
        NotificationService notificationService
    )
    {
        _bookService = bookService;
        _memberService = memberService;
        _notificationService = notificationService;
    }

    public void BorrowBook(int bookID, int memberID)
    {
        if (
            _bookService.FindBook(bookID) && 
            _memberService.checkMember(memberID)
        )
        {
            _notificationService.SendNotification("Book Borrowed Successfully");
        } else _notificationService.SendNotification("Book Borrowed Unsuccessful");
    }
}