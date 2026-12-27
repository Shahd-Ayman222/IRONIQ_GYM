namespace Gym.Application.Interfaces;

public interface IEmailSender
{
    // Sends in the background, so the page answers the same way for any email.
    void Send(string to, string subject, string body);
}
