namespace WebAppTemplate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPets : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.PetModels",
                c => new
                    {
                        PetID = c.Guid(nullable: false),
                        Name = c.String(nullable: false),
                        Breed = c.String(nullable: false),
                        Age = c.Int(nullable: false),
                        MedicalHistory = c.String(nullable: false),
                        FeedingInstructions = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.PetID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.PetModels");
        }
    }
}
