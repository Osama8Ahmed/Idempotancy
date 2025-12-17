namespace App_Idempotency.Entitiy
{
    public class item:common
    {
        public string Name { get; set; }
        public double price { get; set; }
    }



    public class common
    {
        public int Id { get; set; }

    }
}
