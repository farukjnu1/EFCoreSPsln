using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFCoreSP.Migrations
{
    /// <inheritdoc />
    public partial class SpStudents : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    CourseId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CourseName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.CourseId);
                });

            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    StudentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CourseId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.StudentId);
                    table.ForeignKey(
                        name: "FK_Students_Courses_CourseId",
                        column: x => x.CourseId,
                        principalTable: "Courses",
                        principalColumn: "CourseId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Students_CourseId",
                table: "Students",
                column: "CourseId");

            #region Student PROCEDURE for CRUD
            var spGetStudents = @"CREATE PROCEDURE [dbo].[GetStudents]  
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT * FROM Students
                END";
            migrationBuilder.Sql(spGetStudents);

            var spGetStudent = @"CREATE PROCEDURE [dbo].[GetStudent]
                    @StudentId int
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT * FROM Students WHERE StudentId = @StudentId
                END";
            migrationBuilder.Sql(spGetStudent);

            var spAddStudent = @"CREATE PROCEDURE [dbo].[AddStudent]
                (
                    @FirstName varchar(50),
                    @LastName varchar(50),
                    @CourseId int
                )
                AS
                BEGIN
                    SET NOCOUNT ON;
                    INSERT INTO Students (FirstName,LastName,CourseId) VALUES (@FirstName,@LastName,@CourseId)
                END";
            migrationBuilder.Sql(spAddStudent);

            var spUpdateStudent = @"CREATE PROCEDURE [dbo].[UpdateStudent]
                (
                    @FirstName varchar(50),
                    @LastName varchar(50),
                    @CourseId int,
                    @StudentId int
                )
                AS
                BEGIN
                    SET NOCOUNT ON;
                    UPDATE Students SET FirstName=@FirstName,LastName=@LastName,CourseId=@CourseId WHERE StudentId=@StudentId
                END";
            migrationBuilder.Sql(spUpdateStudent);

            var sp4 = @"CREATE PROCEDURE DeleteStudent 
            @StudentId int
            AS
            BEGIN
            DELETE FROM Students WHERE StudentId=@StudentId
            END";
            migrationBuilder.Sql(sp4);
            #endregion
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Students");

            migrationBuilder.DropTable(
                name: "Courses");

            var GetStudents = @"DROP PROCEDURE GetStudents";
            migrationBuilder.Sql(GetStudents);

            var GetStudent = @"DROP PROCEDURE GetStudent";
            migrationBuilder.Sql(GetStudent);

            var AddStudent = @"DROP PROCEDURE AddStudent";
            migrationBuilder.Sql(AddStudent);

            var UpdateStudent = @"DROP PROCEDURE UpdateStudent";
            migrationBuilder.Sql(UpdateStudent);

            var DeleteStudent = @"DROP PROCEDURE DeleteStudent";
            migrationBuilder.Sql(DeleteStudent);
        }
    }
}
