namespace RentACarApp.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddResetToken : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Users", "ResetToken", c => c.String());
            AddColumn("dbo.Users", "ResetTokenExpiry", c => c.DateTime());
            AlterColumn("dbo.Users", "Password", c => c.String(nullable: false, maxLength: 100));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Users", "Password", c => c.String(nullable: false));
            DropColumn("dbo.Users", "ResetTokenExpiry");
            DropColumn("dbo.Users", "ResetToken");
        }
    }
}
