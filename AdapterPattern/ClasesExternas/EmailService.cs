namespace AdapterPattern.ClasesExternas
{
    // Esta es una clase externa que no podemos modificar, y queremos adaptarla a nuestra interfaz IMessageSender
    public class EmailService
    {
        public void SendEmail(string body)
        {
            Console.WriteLine($"Sending Email: {body}");
        }
    }
}
