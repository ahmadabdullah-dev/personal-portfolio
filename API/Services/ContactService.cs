using Microsoft.Extensions.Options;

namespace API.Services;

public class ContactService : IContactService
{
    private readonly IContactRepository _contactRepository;
    private readonly ReceiverConfiguration _receiverConfiguration;
    private readonly IEmailService _emailService;
    private readonly ILogger<ContactService> _logger;

    public ContactService(
        IContactRepository contactRepository,
        IOptions<ReceiverConfiguration> receiverConfiguration,
        IEmailService emailService,
        ILogger<ContactService> logger)
    {
        _contactRepository = contactRepository;
        _receiverConfiguration = receiverConfiguration.Value;
        _emailService = emailService;
        _logger = logger;
    }

    public async Task<Result<PagedList<ContactDTO>>> GetContactsAsync(PaginationParams p, CancellationToken ct)
    {
        _logger.LogInformation("Fetching contact messages. Page {Page}, PageSize {PageSize}",p.Page, p.PageSize);

        var contacts = await _contactRepository.GetAllAsync(p, ct);

        if (contacts is null || contacts.Items.Count == 0)
        {
            _logger.LogWarning("No contact messages found. Page {Page}, PageSize {PageSize}", p.Page, p.PageSize);
            return Result<PagedList<ContactDTO>>.Failure("No messages found", 404);
        }

        var dtos = new PagedList<ContactDTO>
        {
            Items = contacts.Items.Select(x => new ContactDTO(x.FullName, x.Email, x.Message, x.CreatedAt)).ToList(),
            CurrentPage = contacts.CurrentPage,
            TotalPages = contacts.TotalPages,
            TotalCount = contacts.TotalCount
        };

        _logger.LogInformation("Fetched {ItemCount} contact messages (page {CurrentPage} of {TotalPages}, total {TotalCount})", 
            dtos.Items.Count, dtos.CurrentPage, dtos.TotalPages, dtos.TotalCount);

        return Result<PagedList<ContactDTO>>.Success(dtos);
    }

    public async Task<Result<string>> CreateContactAsync(CreateContactDTO dto, CancellationToken ct)
    {
        _logger.LogInformation("Creating new contact message");

        var contact = new Contact
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Message = dto.Message,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            await _contactRepository.AddAsync(contact, ct);
            await _contactRepository.SaveChangesAsync(ct);
            _logger.LogInformation("Contact message saved with Id {ContactId}", contact.Id);
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning("Saving contact message was cancelled by the client");
            return Result<string>.Failure("Request was cancelled", 499);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to save contact message to the database");
            return Result<string>.Failure("Unexpected error occurred while sending the message", 500);
        }

        try
        {
            await _emailService.SendEmailAsync(_receiverConfiguration.Email,"New Message",
                $"From: {dto.FullName}\nEmail: {dto.Email}\nMessage: {dto.Message}");

            _logger.LogInformation("Notification email sent for contact message {ContactId}", contact.Id);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Contact message {ContactId} was saved but the notification email failed", contact.Id);
        }

        return Result<string>.Success("Message sent successfully");
    }
}