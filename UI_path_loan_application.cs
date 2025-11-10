using System;
using System.Collections.Generic;
using System.Data;
using UiPath.Activities.System.Jobs.Coded;
using UiPath.CodedWorkflows;
using UiPath.Core;
using UiPath.Core.Activities.Storage;
using UiPath.Orchestrator.Client.Models;

namespace UIPath_code_path
{
    public class UI_path_loan_application : CodedWorkflow
    {
        [Workflow]
        public void Execute()
        {
            //uiAutomation => Class Object with native ui-path activities and procedures for automation.
            //Open() => Navigates to given site
            var homeScreen = uiAutomation.Open("Home");
            homeScreen.Click("btnApplyLoan");
            
            //attach() => Allows you to open new pages on an existing or running automation process
            var loanScreen = uiAutomation.Attach("Loans");
            loanScreen.Click("btnLoanApply"); 
            
            //TypeInto(element, value) => fills in the value on the given element
            var loanFormScreen = uiAutomation.Attach("LoanForm"); 
            loanFormScreen.TypeInto("Email Address", "cecil@lubanzi.tech");
            loanFormScreen.TypeInto("Loan Amount Requested", "200000000");
            
            //SeleckItem(dropdown, value) => interacts and selects the requested item from a dropdown.
            loanFormScreen.SelectItem("Loan Term", "10");
            
            loanFormScreen.TypeInto("txtIncome", "15000000");
            
            loanFormScreen.TypeInto("Age", "32");
            
            loanFormScreen.Click("Submit Loan Application"); 
        }
    }
}