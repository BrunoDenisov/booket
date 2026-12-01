using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Booket.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMaxUpcomingBookingsPerCustomerPolicy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "policy_max_upcoming_bookings_per_customer",
                table: "businesses",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "policy_max_upcoming_bookings_per_customer",
                table: "businesses");
        }
    }
}
