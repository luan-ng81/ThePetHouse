namespace WebAppTemplate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPetOwnerships : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.ContactUs", newName: "ContactUsModels");
            CreateTable(
                "dbo.PetOwnershipModels",
                c => new
                    {
                        PetOwnershipID = c.Guid(nullable: false),
                        PetOwnerID = c.Guid(nullable: false),
                        PetID = c.Guid(nullable: false),
                    })
                .PrimaryKey(t => t.PetOwnershipID)
                .ForeignKey("dbo.PetModels", t => t.PetID, cascadeDelete: true)
                .ForeignKey("dbo.PetOwnerModels", t => t.PetOwnerID, cascadeDelete: true)
                .Index(t => t.PetOwnerID)
                .Index(t => t.PetID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.PetOwnershipModels", "PetOwnerID", "dbo.PetOwnerModels");
            DropForeignKey("dbo.PetOwnershipModels", "PetID", "dbo.PetModels");
            DropIndex("dbo.PetOwnershipModels", new[] { "PetID" });
            DropIndex("dbo.PetOwnershipModels", new[] { "PetOwnerID" });
            DropTable("dbo.PetOwnershipModels");
            RenameTable(name: "dbo.ContactUsModels", newName: "ContactUs");
        }
    }
}
