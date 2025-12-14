using FluentMigrator;

namespace rinha_backend_c_.configs
{
    [Migration(20251214)]
    public class DatabaseInitialConfig : Migration
    {
        public override void Down()
        {
            Delete.Table("payments");
        }

        public override void Up()
        {
            Create.Table("payments")
                .WithColumn("correlationId").AsGuid().PrimaryKey()
                .WithColumn("amount").AsDouble().NotNullable()
                .WithColumn("requestedAt").AsDateTime().NotNullable()
                .WithColumn("gateway").AsInt16().NotNullable();
        }
    }
}
