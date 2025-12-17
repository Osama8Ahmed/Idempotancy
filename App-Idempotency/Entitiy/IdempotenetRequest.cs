namespace App_Idempotency.Entitiy
{
    public class IdempotenetRequest
    {
        public Guid id { get; set; }
        public string RequestName { get; set; }
        public DateTime CreateOn { get; set; }
    }
}
