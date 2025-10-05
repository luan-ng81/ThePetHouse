namespace WebAppTemplate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCreatedDateForModels : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.BookingModels", "DatetimeCreated", c => c.DateTime(nullable: false));
            AddColumn("dbo.EmployeeModels", "DatetimeCreated", c => c.DateTime(nullable: false));
            AddColumn("dbo.PetModels", "DatetimeCreated", c => c.DateTime(nullable: false));
            AddColumn("dbo.PetOwnerModels", "DatetimeCreated", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.PetOwnerModels", "DatetimeCreated");
            DropColumn("dbo.PetModels", "DatetimeCreated");
            DropColumn("dbo.EmployeeModels", "DatetimeCreated");
            DropColumn("dbo.BookingModels", "DatetimeCreated");
        }
    }
}
