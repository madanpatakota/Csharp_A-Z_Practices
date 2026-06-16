using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceBasics
{

    /// <summary>
    ///  So here interface1 is a kind of contract which is having the set of rules.
    ///  If any class is implementing this interface then it should follow the rules of this interface.
    /// </summary>
    interface interface1
    {
        int Property1 { get; set; }
        string Property2 { get; set; }
        int method1();
        bool method2();
        void method3();
        string method4(int a, int b);
        string name { get; set; }
        string location { get; set; }
    }

    //interface GovermnetOrganizationSystem
    //{
    //    // Properties
    //    string RegistrationNumber { get; set; }
    //    string CompanyType { get; set; }

    //    // Methods with different return types
    //    bool RegisterCompany(string companyName);
    //    decimal PayTaxes(decimal revenue);
    //    string FollowLaborLaws();
    //}


}


/*Keep in mind we are going to use interfaces in Project to implement the rules into classes . WE cannot directly implement rules into the interface*/
