using AdapterPattern.ClasesExternas;
using AdapterPattern.Interfaces;

namespace AdapterPattern.Adapter
{
    // Este es el adaptador que convierte la interfaz de EmailService a IMessageSender
    public class EmailAdapter : IMessageSender
    {
        private readonly EmailService _emailService;

        public EmailAdapter(EmailService emailService)
        {
            _emailService = emailService;
        }

        public void Send(string message)
        {
            _emailService.SendEmail(message);
        }
    }
}
