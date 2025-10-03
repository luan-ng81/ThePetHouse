namespace WebAppTemplate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddBookings : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.BookingModels",
                c => new
                    {
                        BookingID = c.Guid(nullable: false),
                        PetOwnerID = c.Guid(nullable: false),
                        PetID = c.Guid(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                        BookingStartTime = c.DateTime(nullable: false),
                        BookingEndTime = c.DateTime(nullable: false),
                        CheckedIn = c.DateTime(),
                        CheckedOut = c.DateTime(),
                        Status = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.BookingID)
                .ForeignKey("dbo.PetModels", t => t.PetID, cascadeDelete: true)
                .ForeignKey("dbo.PetOwnerModels", t => t.PetOwnerID, cascadeDelete: true)
                .Index(t => t.PetOwnerID)
                .Index(t => t.PetID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.BookingModels", "PetOwnerID", "dbo.PetOwnerModels");
            DropForeignKey("dbo.BookingModels", "PetID", "dbo.PetModels");
            DropIndex("dbo.BookingModels", new[] { "PetID" });
            DropIndex("dbo.BookingModels", new[] { "PetOwnerID" });
            DropTable("dbo.BookingModels");
        }
    }
}
