namespace WebAppTemplate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateContactUs : DbMigration
    {
        public override void Up()
        {
            RenameTable(name: "dbo.ContactUsModels", newName: "ContactUsSubmissions");
            DropForeignKey("dbo.ContactUsModels", "PetOwnerID", "dbo.PetOwnerModels");
            DropIndex("dbo.ContactUsSubmissions", new[] { "PetOwnerID" });
            DropPrimaryKey("dbo.ContactUsSubmissions");
            AddColumn("dbo.ContactUsSubmissions", "ContactUsSubmissionId", c => c.Guid(nullable: false, identity: true));
            AddColumn("dbo.ContactUsSubmissions", "FullName", c => c.String(nullable: false, maxLength: 100));
            AddColumn("dbo.ContactUsSubmissions", "Email", c => c.String(nullable: false, maxLength: 255));
            AddColumn("dbo.ContactUsSubmissions", "PhoneNumber", c => c.String(maxLength: 20));
            AddColumn("dbo.ContactUsSubmissions", "Subject", c => c.String(nullable: false, maxLength: 200));
            AddColumn("dbo.ContactUsSubmissions", "Message", c => c.String(nullable: false, maxLength: 2000));
            AddColumn("dbo.ContactUsSubmissions", "SubmittedDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.ContactUsSubmissions", "IpAddress", c => c.String(maxLength: 45));
            AddColumn("dbo.ContactUsSubmissions", "IsResolved", c => c.Boolean(nullable: false));
            AlterColumn("dbo.ContactUsSubmissions", "PetOwnerID", c => c.Guid());
            AddPrimaryKey("dbo.ContactUsSubmissions", "ContactUsSubmissionId");
            CreateIndex("dbo.ContactUsSubmissions", "PetOwnerID");
            AddForeignKey("dbo.ContactUsSubmissions", "PetOwnerID", "dbo.PetOwnerModels", "PetOwnerID");
            DropColumn("dbo.ContactUsSubmissions", "ContactUsID");
            DropColumn("dbo.ContactUsSubmissions", "Title");
            DropColumn("dbo.ContactUsSubmissions", "Content");
            DropColumn("dbo.ContactUsSubmissions", "SentDate");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ContactUsSubmissions", "SentDate", c => c.DateTime(nullable: false));
            AddColumn("dbo.ContactUsSubmissions", "Content", c => c.String(nullable: false));
            AddColumn("dbo.ContactUsSubmissions", "Title", c => c.String(nullable: false));
            AddColumn("dbo.ContactUsSubmissions", "ContactUsID", c => c.Guid(nullable: false));
            DropForeignKey("dbo.ContactUsSubmissions", "PetOwnerID", "dbo.PetOwnerModels");
            DropIndex("dbo.ContactUsSubmissions", new[] { "PetOwnerID" });
            DropPrimaryKey("dbo.ContactUsSubmissions");
            AlterColumn("dbo.ContactUsSubmissions", "PetOwnerID", c => c.Guid(nullable: false));
            DropColumn("dbo.ContactUsSubmissions", "IsResolved");
            DropColumn("dbo.ContactUsSubmissions", "IpAddress");
            DropColumn("dbo.ContactUsSubmissions", "SubmittedDate");
            DropColumn("dbo.ContactUsSubmissions", "Message");
            DropColumn("dbo.ContactUsSubmissions", "Subject");
            DropColumn("dbo.ContactUsSubmissions", "PhoneNumber");
            DropColumn("dbo.ContactUsSubmissions", "Email");
            DropColumn("dbo.ContactUsSubmissions", "FullName");
            DropColumn("dbo.ContactUsSubmissions", "ContactUsSubmissionId");
            AddPrimaryKey("dbo.ContactUsSubmissions", "ContactUsID");
            CreateIndex("dbo.ContactUsSubmissions", "PetOwnerID");
            AddForeignKey("dbo.ContactUsModels", "PetOwnerID", "dbo.PetOwnerModels", "PetOwnerID", cascadeDelete: true);
            RenameTable(name: "dbo.ContactUsSubmissions", newName: "ContactUsModels");
        }
    }
}
