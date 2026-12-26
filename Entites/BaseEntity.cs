namespace ClinicSystem_Part01.Entites
{
    public class BaseEntity<TKey>
    {
        public TKey Id { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.Now;
    }
}
