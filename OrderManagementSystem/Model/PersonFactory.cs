namespace OrderManagementSystem.Model;

using OrderManagementSystem.Interfaces;

public static class PersonFactory
{
    public static IPerson GetPerson(PersonType type)
    {
        IPerson person = null;

        switch (type){
            case PersonType.CUSTOMER:
                person = new Customer(); break;
            case PersonType.EMPLOYEE:
                person = new Employee(); break;
        }
        return person;
    }

}


public enum PersonType
{
    CUSTOMER,
    EMPLOYEE
}