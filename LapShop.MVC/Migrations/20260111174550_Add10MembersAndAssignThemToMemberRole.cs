using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LapShop.MVC.Migrations
{
    /// <inheritdoc />
    public partial class Add10MembersAndAssignThemToMemberRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "01978f6e-267c-7c96-b179-d2e08d73f69b",
                column: "FirstName",
                value: "Lap Shop");

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Address", "City", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "IsDisabled", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TbItemId", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "11978f6e-267c-7c96-b179-d2e08d730001", 0, "23-st - Kopri Elopa", "Cairo", "c1111111-267c-7c96-b179-d2e127b30001", "member1@lap-shop.com", true, "Lap Shop", false, "Member1", false, null, "MEMBER1@LAP-SHOP.COM", "MEMBER1@LAP-SHOP.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "0101000001", false, "11111111C16C49B9B2300A03094FAF01", null, false, "member1@lap-shop.com" },
                    { "11978f6e-267c-7c96-b179-d2e08d730002", 0, "15-st - Nasr City", "Cairo", "c2222222-267c-7c96-b179-d2e127b30002", "member2@lap-shop.com", true, "Lap Shop", false, "Member2", false, null, "MEMBER2@LAP-SHOP.COM", "MEMBER2@LAP-SHOP.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "0101000002", false, "22222222C16C49B9B2300A03094FAF02", null, false, "member2@lap-shop.com" },
                    { "11978f6e-267c-7c96-b179-d2e08d730003", 0, "7-st - Heliopolis", "Cairo", "c3333333-267c-7c96-b179-d2e127b30003", "member3@lap-shop.com", true, "Lap Shop", false, "Member3", false, null, "MEMBER3@LAP-SHOP.COM", "MEMBER3@LAP-SHOP.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "0101000003", false, "33333333C16C49B9B2300A03094FAF03", null, false, "member3@lap-shop.com" },
                    { "11978f6e-267c-7c96-b179-d2e08d730004", 0, "10-st - Smouha", "Alexandria", "c4444444-267c-7c96-b179-d2e127b30004", "member4@lap-shop.com", true, "Lap Shop", false, "Member4", false, null, "MEMBER4@LAP-SHOP.COM", "MEMBER4@LAP-SHOP.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "0101000004", false, "44444444C16C49B9B2300A03094FAF04", null, false, "member4@lap-shop.com" },
                    { "11978f6e-267c-7c96-b179-d2e08d730005", 0, "21-st - Miami", "Alexandria", "c5555555-267c-7c96-b179-d2e127b30005", "member5@lap-shop.com", true, "Lap Shop", false, "Member5", false, null, "MEMBER5@LAP-SHOP.COM", "MEMBER5@LAP-SHOP.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "0101000005", false, "55555555C16C49B9B2300A03094FAF05", null, false, "member5@lap-shop.com" },
                    { "11978f6e-267c-7c96-b179-d2e08d730006", 0, "5-st - Faisal", "Giza", "c6666666-267c-7c96-b179-d2e127b30006", "member6@lap-shop.com", true, "Lap Shop", false, "Member6", false, null, "MEMBER6@LAP-SHOP.COM", "MEMBER6@LAP-SHOP.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "0101000006", false, "66666666C16C49B9B2300A03094FAF06", null, false, "member6@lap-shop.com" },
                    { "11978f6e-267c-7c96-b179-d2e08d730007", 0, "12-st - Haram", "Giza", "c7777777-267c-7c96-b179-d2e127b30007", "member7@lap-shop.com", true, "Lap Shop", false, "Member7", false, null, "MEMBER7@LAP-SHOP.COM", "MEMBER7@LAP-SHOP.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "0101000007", false, "77777777C16C49B9B2300A03094FAF07", null, false, "member7@lap-shop.com" },
                    { "11978f6e-267c-7c96-b179-d2e08d730008", 0, "3-st - El Mahalla", "Gharbia", "c8888888-267c-7c96-b179-d2e127b30008", "member8@lap-shop.com", true, "Lap Shop", false, "Member8", false, null, "MEMBER8@LAP-SHOP.COM", "MEMBER8@LAP-SHOP.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "0101000008", false, "88888888C16C49B9B2300A03094FAF08", null, false, "member8@lap-shop.com" },
                    { "11978f6e-267c-7c96-b179-d2e08d730009", 0, "8-st - Talkha", "Dakahlia", "c9999999-267c-7c96-b179-d2e127b30009", "member9@lap-shop.com", true, "Lap Shop", false, "Member9", false, null, "MEMBER9@LAP-SHOP.COM", "MEMBER9@LAP-SHOP.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "0101000009", false, "99999999C16C49B9B2300A03094FAF09", null, false, "member9@lap-shop.com" },
                    { "11978f6e-267c-7c96-b179-d2e08d730010", 0, "14-st - El Mansoura", "Dakahlia", "cAAAAAAAA-267c-7c96-b179-d2e127b30010", "member10@lap-shop.com", true, "Lap Shop", false, "Member10", false, null, "MEMBER10@LAP-SHOP.COM", "MEMBER10@LAP-SHOP.COM", "AQAAAAIAAYagAAAAEOm19rPH9+gX4oopeWRXkyo+gPyFA3OBPZVkNori56HqKq38sCBNntaiBa7n8sADpA==", "0101000010", false, "AAAAAAAAC16C49B9B2300A03094FAF10", null, false, "member10@lap-shop.com" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730001" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730002" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730003" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730004" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730005" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730006" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730007" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730008" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730009" },
                    { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730010" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730001" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730002" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730003" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730004" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730005" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730006" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730007" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730008" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730009" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01979187-c392-77be-89d1-ffe7d2df25d4", "11978f6e-267c-7c96-b179-d2e08d730010" });

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11978f6e-267c-7c96-b179-d2e08d730001");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11978f6e-267c-7c96-b179-d2e08d730002");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11978f6e-267c-7c96-b179-d2e08d730003");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11978f6e-267c-7c96-b179-d2e08d730004");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11978f6e-267c-7c96-b179-d2e08d730005");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11978f6e-267c-7c96-b179-d2e08d730006");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11978f6e-267c-7c96-b179-d2e08d730007");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11978f6e-267c-7c96-b179-d2e08d730008");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11978f6e-267c-7c96-b179-d2e08d730009");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "11978f6e-267c-7c96-b179-d2e08d730010");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "01978f6e-267c-7c96-b179-d2e08d73f69b",
                column: "FirstName",
                value: "Survey Basket");
        }
    }
}
