namespace WebAppTemplate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPayments : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PaymentModels",
                c => new
                    {
                        PaymentID = c.Guid(nullable: false),
                        BookingID = c.Guid(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Status = c.Int(nullable: false),
                        PaymentMethod = c.String(nullable: false),
                        PaymentDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.PaymentID)
                .ForeignKey("dbo.BookingModels", t => t.BookingID, cascadeDelete: true)
                .Index(t => t.BookingID);
            
            AddColumn("dbo.ReviewModels", "ReviewedDate", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PaymentModels", "BookingID", "dbo.BookingModels");
            DropIndex("dbo.PaymentModels", new[] { "BookingID" });
            DropColumn("dbo.ReviewModels", "ReviewedDate");
            DropTable("dbo.PaymentModels");
        }
    }
}
