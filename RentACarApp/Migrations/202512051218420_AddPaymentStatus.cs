namespace RentACarApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPaymentStatus : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Bookings", "PaymentStatus", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Bookings", "PaymentStatus");
        }
    }
}
