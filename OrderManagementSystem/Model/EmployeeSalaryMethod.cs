namespace OrderManagementSystem.Model;

public class EmployeeSalaryMethod
{
    public static List<string> GetSalaryMethodsNames() {
      return  Enum.GetNames(typeof(SalaryMethod)).ToList();
    }
    public static SalaryMethod GetSalaryMethodByName(string type)
        => GetSalaryMethods().Find(t => t.ToString().Equals(type.ToUpper()));

    public static List<SalaryMethod> GetSalaryMethods() =>
        Enum.GetValues(typeof(SalaryMethod)).OfType<SalaryMethod>().ToList();
}

public enum SalaryMethod
{
    PAID_PER_HOUR,
    PAID_PER_DAY,
    PAID_PER_MONTH
    // PAIDPERWORK ??
}