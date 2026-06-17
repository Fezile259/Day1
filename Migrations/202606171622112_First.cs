namespace Day1.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class First : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Departments",
                c => new
                    {
                        DepartmentId = c.Int(nullable: false, identity: true),
                        DepartmentName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.DepartmentId);
            
            CreateTable(
                "dbo.Staffs",
                c => new
                    {
                        staffId = c.String(nullable: false, maxLength: 15),
                        staffName = c.String(nullable: false),
                        Surname = c.String(nullable: false),
                        staffPhone = c.String(nullable: false),
                        HoursWorked = c.Int(nullable: false),
                        DepartmentID = c.Int(nullable: false),
                        staffWage = c.Double(nullable: false),
                    })
                .PrimaryKey(t => t.staffId)
                .ForeignKey("dbo.Departments", t => t.DepartmentID, cascadeDelete: true)
                .Index(t => t.DepartmentID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Staffs", "DepartmentID", "dbo.Departments");
            DropIndex("dbo.Staffs", new[] { "DepartmentID" });
            DropTable("dbo.Staffs");
            DropTable("dbo.Departments");
        }
    }
}
