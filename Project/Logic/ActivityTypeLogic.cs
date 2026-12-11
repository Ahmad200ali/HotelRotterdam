public class ActivityTypeLogic
{
    private readonly ActivityTypeAccess _access = new();

    public List<ActivityTypeModel> GetAll() => _access.GetAll();

    public bool Add(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || _access.GetByName(name.Trim()) != null)
            return false;

        _access.Add(name.Trim());
        return true;
    }

    public bool Delete(int id)
    {
        if (id <= 0 || _access.GetByID(id) == null || _access.IsUsed(id))
            return false;

        return _access.Delete(id);
    }
}
