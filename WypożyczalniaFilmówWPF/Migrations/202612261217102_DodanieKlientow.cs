namespace WypożyczalniaFilmówWPF.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DodanieKlientow : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Klients",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Imie = c.String(),
                        Nazwisko = c.String(),
                        Adres = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            AddColumn("dbo.Films", "KlientId", c => c.Int());
            CreateIndex("dbo.Films", "KlientId");
            AddForeignKey("dbo.Films", "KlientId", "dbo.Klients", "Id");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Films", "KlientId", "dbo.Klients");
            DropIndex("dbo.Films", new[] { "KlientId" });
            DropColumn("dbo.Films", "KlientId");
            DropTable("dbo.Klients");
        }
    }
}
