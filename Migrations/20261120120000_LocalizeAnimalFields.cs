using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnimalSanctuary.Migrations
{
    /// <inheritdoc />
    public partial class LocalizeAnimalFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Існуючі англійські значення зберігаємо: перейменовуємо колонки, а не видаляємо їх.
            migrationBuilder.RenameColumn(name: "Name", table: "Animals", newName: "NameEn");
            migrationBuilder.RenameColumn(name: "Breed", table: "Animals", newName: "BreedEn");
            migrationBuilder.RenameColumn(name: "Description", table: "Animals", newName: "DescriptionEn");

            migrationBuilder.AddColumn<string>(
                name: "NameUk",
                table: "Animals",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "BreedUk",
                table: "Animals",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionUk",
                table: "Animals",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: false,
                defaultValue: "");

            // Українські переклади для демонстраційних тварин, які вже є в базі.
            migrationBuilder.Sql(
                "UPDATE Animals SET NameUk = N'Рекс', BreedUk = N'Німецька вівчарка', DescriptionUk = N'Рекс — відданий і енергійний пес. Він любить довгі прогулянки, знає базові команди та добре ладнає з людьми.' WHERE NameEn = N'Rex' AND NameUk = N''");
            migrationBuilder.Sql(
                "UPDATE Animals SET NameUk = N'Белла', BreedUk = N'Лабрадор-ретривер', DescriptionUk = N'Белла — лагідна й дружелюбна дівчинка, яка обожнює дітей і любить грати з м''ячиком у дворі.' WHERE NameEn = N'Bella' AND NameUk = N''");
            migrationBuilder.Sql(
                "UPDATE Animals SET NameUk = N'Вуса', BreedUk = N'Британська короткошерста', DescriptionUk = N'Вуса — спокійний і незалежний кіт. Він любить тихі місця, м''які ковдри та вечірні обійми.' WHERE NameEn = N'Whiskers' AND NameUk = N''");
            migrationBuilder.Sql(
                "UPDATE Animals SET NameUk = N'Луна', BreedUk = N'Домашня короткошерста', DescriptionUk = N'Луна — грайливе кошеня, яке зараз завершує лікування. Незабаром воно буде готове до нового дому.' WHERE NameEn = N'Luna' AND NameUk = N''");
            migrationBuilder.Sql(
                "UPDATE Animals SET NameUk = N'Рокі', BreedUk = N'Метис', DescriptionUk = N'Рокі — дорослий і дуже спокійний пес. Ідеальний компаньйон для тихих прогулянок і довгого сну.' WHERE NameEn = N'Rocky' AND NameUk = N''");
            migrationBuilder.Sql(
                "UPDATE Animals SET NameUk = N'Пухнастик', BreedUk = N'Ангорський кролик', DescriptionUk = N'Пухнастик — м''яка й допитлива крольчиха. Вона любить свіжі овочі та досліджувати нові місця.' WHERE NameEn = N'Fluffy' AND NameUk = N''");
            migrationBuilder.Sql(
                "UPDATE Animals SET NameUk = N'Ківі', BreedUk = N'Хвилястий папуга', DescriptionUk = N'Ківі — веселий і балакучий папуга. Він насвистує прості мелодії та прикрашає кожен ранок.' WHERE NameEn = N'Kiwi' AND NameUk = N''");
            migrationBuilder.Sql(
                "UPDATE Animals SET NameUk = N'Арахіс', BreedUk = N'Сирійський хом''як', DescriptionUk = N'Арахіс — маленький і кумедний хом''ячок. Нещодавно він знайшов нову родину — щаслива історія нашого притулку!' WHERE NameEn = N'Peanut' AND NameUk = N''");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "NameUk", table: "Animals");
            migrationBuilder.DropColumn(name: "BreedUk", table: "Animals");
            migrationBuilder.DropColumn(name: "DescriptionUk", table: "Animals");

            migrationBuilder.RenameColumn(name: "NameEn", table: "Animals", newName: "Name");
            migrationBuilder.RenameColumn(name: "BreedEn", table: "Animals", newName: "Breed");
            migrationBuilder.RenameColumn(name: "DescriptionEn", table: "Animals", newName: "Description");
        }
    }
}
