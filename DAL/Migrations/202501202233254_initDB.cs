namespace DAL.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class initDB : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.atts",
                c => new
                    {
                        aid = c.Int(nullable: false, identity: true),
                        adate = c.DateTime(nullable: false),
                        astatus = c.Boolean(nullable: false),
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.aid)
                .ForeignKey("dbo.Stus", t => t.Id, cascadeDelete: true)
                .Index(t => t.Id);
            
            CreateTable(
                "dbo.Stus",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false),
                        PName = c.String(nullable: false),
                        Age = c.Int(nullable: false),
                        Grade = c.Single(nullable: false),
                        Address = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.cls",
                c => new
                    {
                        cid = c.Int(nullable: false, identity: true),
                        cname = c.String(nullable: false),
                        Id = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.cid)
                .ForeignKey("dbo.Stus", t => t.Id, cascadeDelete: true)
                .Index(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.atts", "Id", "dbo.Stus");
            DropForeignKey("dbo.cls", "Id", "dbo.Stus");
            DropIndex("dbo.cls", new[] { "Id" });
            DropIndex("dbo.atts", new[] { "Id" });
            DropTable("dbo.cls");
            DropTable("dbo.Stus");
            DropTable("dbo.atts");
        }
    }
}
