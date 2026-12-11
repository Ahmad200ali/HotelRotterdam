namespace UnitTests;

[TestClass]
public sealed class DishTypeTests
{
    [TestMethod]
    public void RenamedTypeIsAlsoChangedOnItsDishes()
    {
        // arrange
        DishTypeLogic typeLogic = new();
        DishLogic dishLogic = new();
        typeLogic.AddDishType("Test type old");
        DishTypeModel type = typeLogic.GetAllDishTypes().Last(t => t.Name == "Test type old");
        dishLogic.Add(new DishModel(0, "Test dish rename type", "Test type old", "test", 5));
        DishModel dish = dishLogic.GetByName("Test dish rename type");

        // act
        bool renamed = typeLogic.UpdateDishType(type.ID, "Test type new");

        // assert
        Assert.IsTrue(renamed);
        Assert.IsTrue(typeLogic.GetAllDishTypes().Any(t => t.ID == type.ID && t.Name == "Test type new"));
        Assert.AreEqual("Test type new", dishLogic.GetByID(dish.ID).Type);
        Assert.IsTrue(typeLogic.IsInUse(type.ID));

        dishLogic.Delete(dish.ID);
        typeLogic.DeleteDishType(type.ID);
    }

    [TestMethod]
    public void TypeCanNotGetTheNameOfAnotherType()
    {
        // arrange
        DishTypeLogic typeLogic = new();
        typeLogic.AddDishType("Test type first");
        typeLogic.AddDishType("Test type second");
        DishTypeModel second = typeLogic.GetAllDishTypes().Last(t => t.Name == "Test type second");

        // act
        bool renamed = typeLogic.UpdateDishType(second.ID, "Test type first");

        // assert
        Assert.IsFalse(renamed);
        Assert.IsTrue(typeLogic.GetAllDishTypes().Any(t => t.ID == second.ID && t.Name == "Test type second"));

        // keeping the same name is fine
        Assert.IsTrue(typeLogic.UpdateDishType(second.ID, "Test type second"));

        typeLogic.DeleteDishType(second.ID);
        typeLogic.DeleteDishType(typeLogic.GetAllDishTypes().Last(t => t.Name == "Test type first").ID);
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow(null)]
    public void TypeCanNotGetAnEmptyName(string name)
    {
        // arrange
        DishTypeLogic typeLogic = new();
        typeLogic.AddDishType("Test type empty name");
        DishTypeModel type = typeLogic.GetAllDishTypes().Last(t => t.Name == "Test type empty name");

        // act
        bool renamed = typeLogic.UpdateDishType(type.ID, name);

        // assert
        Assert.IsFalse(renamed);

        typeLogic.DeleteDishType(type.ID);
    }

    [DataTestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    [DataRow(999999)] // this type doesnt exist
    public void UnknownTypeCanNotBeRenamed(int id)
    {
        DishTypeLogic typeLogic = new();

        Assert.IsFalse(typeLogic.UpdateDishType(id, "Test type unknown"));
    }
}
