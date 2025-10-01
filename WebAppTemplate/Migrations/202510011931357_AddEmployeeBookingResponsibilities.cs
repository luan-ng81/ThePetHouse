namespace WebAppTemplate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddEmployeeBookingResponsibilities : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.EmployeeBookingResponsibilityModels",
                c => new
                    {
                        EmployeeBookingResponsibilityID = c.Guid(nullable: false),
                        EmployeeID = c.Guid(nullable: false),
                        BookingID = c.Guid(nullable: false),
                        IsPrimaryCaretaker = c.Boolean(nullable: false),
                        AssignedDate = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.EmployeeBookingResponsibilityID)
                .ForeignKey("dbo.BookingModels", t => t.BookingID, cascadeDelete: true)
                .ForeignKey("dbo.EmployeeModels", t => t.EmployeeID, cascadeDelete: true)
                .Index(t => t.EmployeeID)
                .Index(t => t.BookingID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.EmployeeBookingResponsibilityModels", "EmployeeID", "dbo.EmployeeModels");
            DropForeignKey("dbo.EmployeeBookingResponsibilityModels", "BookingID", "dbo.BookingModels");
            DropIndex("dbo.EmployeeBookingResponsibilityModels", new[] { "BookingID" });
            DropIndex("dbo.EmployeeBookingResponsibilityModels", new[] { "EmployeeID" });
            DropTable("dbo.EmployeeBookingResponsibilityModels");
        }
    }
}
