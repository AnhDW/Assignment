using System.ComponentModel.DataAnnotations.Schema;

namespace WebApp.API.Entities
{
    [Table("TraoDoi")]
    public class Chat
    {
        public int Id { get; set; }
        [Column("IdNguoiGui")]
        public string SenderId { get; set; }
        [Column("TenNguoiGui")]
        public string SenderName { get; set; }
        [Column("IdNguoiNhan")]
        public string ReceiverId { get; set; }
        [Column("TenNguoiNhan")]
        public string ReceiverName { get; set; }
        [Column("NoiDung")]
        public string Content { get; set; }
        public bool SenderDeleted { get; set; }
        public bool RecipientDeleted { get; set; }
        [Column("NgayDoc")]
        public DateTime? DateRead { get; set; }
        [Column("NgayTao")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public ApplicationUser Sender { get; set; }
        public ApplicationUser Receiver { get; set; }
    }
}
