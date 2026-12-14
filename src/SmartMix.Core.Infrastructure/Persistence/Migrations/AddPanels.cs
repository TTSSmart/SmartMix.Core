using FluentMigrator;

namespace SmartMix.Core.Infrastructure.Persistence.Migrations;

[Migration(20240101003)]
public class AddPanels : Migration
{
    public override void Up()
    {
        Create.Table("panels")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("name").AsString(100).NotNullable()
            .WithColumn("line_number").AsInt32().NotNullable().WithDefaultValue(1)
            .WithColumn("address").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("is_enabled").AsBoolean().NotNullable().WithDefaultValue(true);

        Create.Table("panel_elements")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("panel_id").AsInt32().NotNullable()
            .WithColumn("name").AsString(100).NotNullable()
            .WithColumn("register_address").AsInt32().NotNullable()
            .WithColumn("register_type").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("x").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("y").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("width").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("height").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("is_visible").AsBoolean().NotNullable().WithDefaultValue(true);

        Create.ForeignKey("fk_panel_elements_panel")
            .FromTable("panel_elements").ForeignColumn("panel_id")
            .ToTable("panels").PrimaryColumn("id");
    }

    public override void Down()
    {
        Delete.ForeignKey("fk_panel_elements_panel").OnTable("panel_elements");
        Delete.Table("panel_elements");
        Delete.Table("panels");
    }
}