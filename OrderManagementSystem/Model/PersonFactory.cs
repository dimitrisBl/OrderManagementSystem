namespace OrderManagementSystem.Model;

using OrderManagementSystem.Interfaces;

public static class PersonFactory
{
    public static IPerson GetPerson(PersonType type)
    {
        switch (type){
            case PersonType.CUSTOMER:
                return new Customer();
            case PersonType.EMPLOYEE:
                return new Employee();
        } 
        return null;
    }
}


public enum PersonType
{
    CUSTOMER,
    EMPLOYEE
}