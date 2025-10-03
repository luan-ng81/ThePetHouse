namespace WebAppTemplate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddReviews : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ReviewModels",
                c => new
                    {
                        ReviewID = c.Guid(nullable: false),
                        PetOwnerID = c.Guid(nullable: false),
                        PetID = c.Guid(nullable: false),
                        BookingID = c.Guid(nullable: false),
                        Comment = c.String(nullable: false),
                        Rating = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ReviewID)
                .ForeignKey("dbo.PetModels", t => t.PetID, cascadeDelete: true)
                .ForeignKey("dbo.PetOwnerModels", t => t.PetOwnerID, cascadeDelete: true)
                .Index(t => t.PetOwnerID)
                .Index(t => t.PetID);
            
            AddColumn("dbo.BookingModels", "Review_ReviewID", c => c.Guid());
            CreateIndex("dbo.BookingModels", "Review_ReviewID");
            AddForeignKey("dbo.BookingModels", "Review_ReviewID", "dbo.ReviewModels", "ReviewID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ReviewModels", "PetOwnerID", "dbo.PetOwnerModels");
            DropForeignKey("dbo.ReviewModels", "PetID", "dbo.PetModels");
            DropForeignKey("dbo.BookingModels", "Review_ReviewID", "dbo.ReviewModels");
            DropIndex("dbo.ReviewModels", new[] { "PetID" });
            DropIndex("dbo.ReviewModels", new[] { "PetOwnerID" });
            DropIndex("dbo.BookingModels", new[] { "Review_ReviewID" });
            DropColumn("dbo.BookingModels", "Review_ReviewID");
            DropTable("dbo.ReviewModels");
        }
    }
}
