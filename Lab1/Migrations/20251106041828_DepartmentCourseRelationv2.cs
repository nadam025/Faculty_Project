using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lab1.Migrations
{
    /// <inheritdoc />
    public partial class DepartmentCourseRelationv2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DepartmentCourse_Courses_CourseId",
                table: "DepartmentCourse");

            migrationBuilder.DropForeignKey(
                name: "FK_DepartmentCourse_Departments_DepartmentId",
                table: "DepartmentCourse");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DepartmentCourse",
                table: "DepartmentCourse");

            migrationBuilder.RenameTable(
                name: "DepartmentCourse",
                newName: "DepartmentCourses");

            migrationBuilder.RenameIndex(
                name: "IX_DepartmentCourse_CourseId",
                table: "DepartmentCourses",
                newName: "IX_DepartmentCourses_CourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DepartmentCourses",
                table: "DepartmentCourses",
                columns: new[] { "DepartmentId", "CourseId" });

            migrationBuilder.AddForeignKey(
                name: "FK_DepartmentCourses_Courses_CourseId",
                table: "DepartmentCourses",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DepartmentCourses_Departments_DepartmentId",
                table: "DepartmentCourses",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DepartmentCourses_Courses_CourseId",
                table: "DepartmentCourses");

            migrationBuilder.DropForeignKey(
                name: "FK_DepartmentCourses_Departments_DepartmentId",
                table: "DepartmentCourses");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DepartmentCourses",
                table: "DepartmentCourses");

            migrationBuilder.RenameTable(
                name: "DepartmentCourses",
                newName: "DepartmentCourse");

            migrationBuilder.RenameIndex(
                name: "IX_DepartmentCourses_CourseId",
                table: "DepartmentCourse",
                newName: "IX_DepartmentCourse_CourseId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DepartmentCourse",
                table: "DepartmentCourse",
                columns: new[] { "DepartmentId", "CourseId" });

            migrationBuilder.AddForeignKey(
                name: "FK_DepartmentCourse_Courses_CourseId",
                table: "DepartmentCourse",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DepartmentCourse_Departments_DepartmentId",
                table: "DepartmentCourse",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
