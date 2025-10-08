namespace WebAppTemplate.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveIpAddressInContactForm : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.ContactUsSubmissions", "IpAddress");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ContactUsSubmissions", "IpAddress", c => c.String(maxLength: 45));
        }
    }
}
