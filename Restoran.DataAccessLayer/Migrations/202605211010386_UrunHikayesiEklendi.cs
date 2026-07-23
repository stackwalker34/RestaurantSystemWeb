namespace Restoran.DataAccessLayer.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UrunHikayesiEklendi : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Uruns", "UrunHikayesi", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Uruns", "UrunHikayesi");
        }
    }
}
