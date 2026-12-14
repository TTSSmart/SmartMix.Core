using FluentMigrator;

namespace SmartMix.Core.Infrastructure.Persistence.Migrations;

[Migration(20240101002)]
public class AddSlice1Relations : Migration
{
    public override void Up()
    {
        // Recipe: связь с клиентом
        Alter.Table("recipes")
            .AddColumn("client_id").AsInt32().Nullable();

        Create.ForeignKey("fk_recipes_client")
            .FromTable("recipes").ForeignColumn("client_id")
            .ToTable("clients").PrimaryColumn("id");

        // Application: 1C-интеграция
        Alter.Table("applications")
            .AddColumn("_1c_guid").AsGuid().Nullable()
            .AddColumn("_1c_number").AsString(50).Nullable();

        // Component: активность
        Alter.Table("components")
            .AddColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true);

        // Product layers (связь продукта с рецептами)
        Create.Table("product_layers")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("product_id").AsInt32().NotNullable()
            .WithColumn("recipe_id").AsInt32().Nullable()
            .WithColumn("volume").AsDecimal(10, 3).NotNullable();

        Create.ForeignKey("fk_product_layers_product")
            .FromTable("product_layers").ForeignColumn("product_id")
            .ToTable("products").PrimaryColumn("id");

        Create.ForeignKey("fk_product_layers_recipe")
            .FromTable("product_layers").ForeignColumn("recipe_id")
            .ToTable("recipes").PrimaryColumn("id");
    }

    public override void Down()
    {
        Delete.ForeignKey("fk_product_layers_recipe").OnTable("product_layers");
        Delete.ForeignKey("fk_product_layers_product").OnTable("product_layers");
        Delete.Table("product_layers");

        Delete.Column("is_active").FromTable("components");
        Delete.Column("_1c_number").FromTable("applications");
        Delete.Column("_1c_guid").FromTable("applications");
        Delete.ForeignKey("fk_recipes_client").OnTable("recipes");
        Delete.Column("client_id").FromTable("recipes");
    }
}