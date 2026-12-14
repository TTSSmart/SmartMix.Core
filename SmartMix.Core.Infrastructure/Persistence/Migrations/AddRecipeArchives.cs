using FluentMigrator;

namespace SmartMix.Core.Infrastructure.Persistence.Migrations;

[Migration(20240101004)]
public class AddRecipeArchives : Migration
{
    public override void Up()
    {
        // Archive recipes
        Create.Table("archive_recipes")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("recipe_id").AsInt32().NotNullable()
            .WithColumn("old_id").AsInt32().Nullable()
            .WithColumn("name").AsString(100).NotNullable()
            .WithColumn("category_id").AsInt32().Nullable()
            .WithColumn("user_id").AsInt32().NotNullable()
            .WithColumn("edit_date").AsDateTime().NotNullable()
            .WithColumn("consider").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("line_number").AsInt32().NotNullable().WithDefaultValue(1);

        Create.Table("archive_recipe_structures")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("archive_recipe_id").AsInt32().NotNullable()
            .WithColumn("component_id").AsInt32().NotNullable()
            .WithColumn("component_name").AsString(100).NotNullable()
            .WithColumn("percentage").AsDecimal(10, 3).NotNullable()
            .WithColumn("target_weight").AsDecimal(10, 3).NotNullable()
            .WithColumn("correct").AsDecimal(10, 3).NotNullable().WithDefaultValue(0)
            .WithColumn("mix_order").AsInt32().NotNullable().WithDefaultValue(0);

        Create.ForeignKey("fk_archive_recipe_structures_recipe")
            .FromTable("archive_recipe_structures").ForeignColumn("archive_recipe_id")
            .ToTable("archive_recipes").PrimaryColumn("id");

        // History recipes
        Create.Table("history_recipes")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("recipe_id").AsInt32().NotNullable()
            .WithColumn("old_id").AsInt32().Nullable()
            .WithColumn("name").AsString(100).NotNullable()
            .WithColumn("category_id").AsInt32().Nullable()
            .WithColumn("user_id").AsInt32().NotNullable()
            .WithColumn("edit_date").AsDateTime().NotNullable()
            .WithColumn("hash").AsString(255).Nullable()
            .WithColumn("line_number").AsInt32().NotNullable().WithDefaultValue(1);

        Create.Table("history_recipe_structures")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("history_recipe_id").AsInt32().NotNullable()
            .WithColumn("component_id").AsInt32().NotNullable()
            .WithColumn("component_name").AsString(100).NotNullable()
            .WithColumn("amount").AsDecimal(10, 3).NotNullable()
            .WithColumn("mix_order").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("correct").AsDecimal(10, 3).NotNullable().WithDefaultValue(0);

        Create.ForeignKey("fk_history_recipe_structures_recipe")
            .FromTable("history_recipe_structures").ForeignColumn("history_recipe_id")
            .ToTable("history_recipes").PrimaryColumn("id");
    }

    public override void Down()
    {
        Delete.ForeignKey("fk_history_recipe_structures_recipe").OnTable("history_recipe_structures");
        Delete.Table("history_recipe_structures");
        Delete.Table("history_recipes");
        Delete.ForeignKey("fk_archive_recipe_structures_recipe").OnTable("archive_recipe_structures");
        Delete.Table("archive_recipe_structures");
        Delete.Table("archive_recipes");
    }
}