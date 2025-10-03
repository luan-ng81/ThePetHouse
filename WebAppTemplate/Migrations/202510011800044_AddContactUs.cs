namespace WebAppTemplate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddContactUs : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ContactUs",
                c => new
                    {
                        ContactUsID = c.Guid(nullable: false),
                        PetOwnerID = c.Guid(nullable: false),
                        Title = c.String(nullable: false),
                        Content = c.String(nullable: false),
                        SentDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ContactUsID)
                .ForeignKey("dbo.PetOwnerModels", t => t.PetOwnerID, cascadeDelete: true)
                .Index(t => t.PetOwnerID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.ContactUs", "PetOwnerID", "dbo.PetOwnerModels");
            DropIndex("dbo.ContactUs", new[] { "PetOwnerID" });
            DropTable("dbo.ContactUs");
        }
    }
}
