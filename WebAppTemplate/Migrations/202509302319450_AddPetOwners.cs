namespace WebAppTemplate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPetOwners : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PetOwnerModels",
                c => new
                    {
                        PetOwnerID = c.Guid(nullable: false),
                        Name = c.String(nullable: false),
                        PhoneNumber = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        Password = c.String(nullable: false),
                        Address = c.String(nullable: false),
                        PaymentInfo = c.String(nullable: false),
                        Role = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.PetOwnerID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.PetOwnerModels");
        }
    }
}
