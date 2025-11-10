using UiPath.CodedWorkflows.DescriptorIntegration;

namespace UIPath_code_path.ObjectRepository
{
    public static class Descriptors
    {
        public static class UiBank
        {
            static string _reference = "k43l0dCojUyB8MsEX4u8sw/hTuBXu0hukOaUibiv_4iNA";
            public static _Implementation._UiBank.__Home Home { get; private set; } = new _Implementation._UiBank.__Home();
            public static _Implementation._UiBank.__LoanForm LoanForm { get; private set; } = new _Implementation._UiBank.__LoanForm();
            public static _Implementation._UiBank.__Loans Loans { get; private set; } = new _Implementation._UiBank.__Loans();
        }
    }
}

namespace UIPath_code_path._Implementation
{
    internal class ScreenDescriptorDefinition : IScreenDescriptorDefinition
    {
        public IScreenDescriptor Screen { get; set; }
        public string Reference { get; set; }
        public string DisplayName { get; set; }
    }

    internal class ElementDescriptorDefinition : IElementDescriptorDefinition
    {
        public IScreenDescriptor Screen { get; set; }
        public string Reference { get; set; }
        public string DisplayName { get; set; }
        public IElementDescriptor ParentElement { get; set; }
        public IElementDescriptor Element { get; set; }
    }

    namespace _UiBank._Home
    {
        public class __btnApplyLoan : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public __btnApplyLoan(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "k43l0dCojUyB8MsEX4u8sw/44YzWfKE1UOdo0bsJPfAmA",
                    DisplayName = "btnApplyLoan",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace _UiBank
    {
        public class __Home : IScreenDescriptor
        {
            public IScreenDescriptorDefinition GetDefinition()
            {
                return _screenDescriptor;
            }

            private readonly ScreenDescriptorDefinition _screenDescriptor;

            public __Home()
            {
                _screenDescriptor = new ScreenDescriptorDefinition
                {
                    Reference = "k43l0dCojUyB8MsEX4u8sw/3DLND-FC5U-UnK3TonqKVw",
                    DisplayName = "Home",
                    Screen = this
                };
                btnApplyLoan = new _Implementation._UiBank._Home.__btnApplyLoan(this, null);
            }

            public _Implementation._UiBank._Home.__btnApplyLoan btnApplyLoan { get; private set; }
        }
    }

    namespace _UiBank._LoanForm
    {
        public class __Age : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public __Age(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "k43l0dCojUyB8MsEX4u8sw/L1HAz-ECzkupe1h92J0B8Q",
                    DisplayName = "Age",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace _UiBank._LoanForm
    {
        public class __btnIncome : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public __btnIncome(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "k43l0dCojUyB8MsEX4u8sw/MnG62id8tUC57cosQgb7LA",
                    DisplayName = "btnIncome",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace _UiBank._LoanForm
    {
        public class __Email_Address : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public __Email_Address(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "k43l0dCojUyB8MsEX4u8sw/lIIzwnQBmUS-cxV6v5N6mw",
                    DisplayName = "Email Address",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace _UiBank._LoanForm
    {
        public class __Loan_Amount_Requested : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public __Loan_Amount_Requested(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "k43l0dCojUyB8MsEX4u8sw/FZyaDfyMXkWXOIbGI6dGpg",
                    DisplayName = "Loan Amount Requested",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace _UiBank._LoanForm
    {
        public class __Loan_Term : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public __Loan_Term(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "k43l0dCojUyB8MsEX4u8sw/-B0p5FFuakSHTjjl4AuRNg",
                    DisplayName = "Loan Term",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace _UiBank._LoanForm
    {
        public class __Submit_Loan_Application : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public __Submit_Loan_Application(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "k43l0dCojUyB8MsEX4u8sw/0xIzAKHqGUW0t16AO3Upyw",
                    DisplayName = "Submit Loan Application",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace _UiBank
    {
        public class __LoanForm : IScreenDescriptor
        {
            public IScreenDescriptorDefinition GetDefinition()
            {
                return _screenDescriptor;
            }

            private readonly ScreenDescriptorDefinition _screenDescriptor;

            public __LoanForm()
            {
                _screenDescriptor = new ScreenDescriptorDefinition
                {
                    Reference = "k43l0dCojUyB8MsEX4u8sw/LovWZPDUcUKFZ2iFmj3EFQ",
                    DisplayName = "LoanForm",
                    Screen = this
                };
                Age = new _Implementation._UiBank._LoanForm.__Age(this, null);
                txtIncome = new _Implementation._UiBank._LoanForm.__btnIncome(this, null);
                Email_Address = new _Implementation._UiBank._LoanForm.__Email_Address(this, null);
                Loan_Amount_Requested = new _Implementation._UiBank._LoanForm.__Loan_Amount_Requested(this, null);
                Loan_Term = new _Implementation._UiBank._LoanForm.__Loan_Term(this, null);
                Submit_Loan_Application = new _Implementation._UiBank._LoanForm.__Submit_Loan_Application(this, null);
            }

            public _Implementation._UiBank._LoanForm.__Age Age { get; private set; }
            public _Implementation._UiBank._LoanForm.__btnIncome txtIncome { get; private set; }
            public _Implementation._UiBank._LoanForm.__Email_Address Email_Address { get; private set; }
            public _Implementation._UiBank._LoanForm.__Loan_Amount_Requested Loan_Amount_Requested { get; private set; }
            public _Implementation._UiBank._LoanForm.__Loan_Term Loan_Term { get; private set; }
            public _Implementation._UiBank._LoanForm.__Submit_Loan_Application Submit_Loan_Application { get; private set; }
        }
    }

    namespace _UiBank._Loans
    {
        public class __btnLoanApply : IElementDescriptor
        {
            private readonly IScreenDescriptor _screenDescriptor;
            private readonly IElementDescriptor _parentElementDescriptor;
            private readonly IElementDescriptorDefinition _elementDescriptor;

            public IElementDescriptorDefinition GetDefinition()
            {
                return _elementDescriptor;
            }

            public __btnLoanApply(IScreenDescriptor screenDescriptor, IElementDescriptor parentElementDescriptor)
            {
                _screenDescriptor = screenDescriptor;
                _parentElementDescriptor = parentElementDescriptor;
                _elementDescriptor = new ElementDescriptorDefinition
                {
                    Reference = "k43l0dCojUyB8MsEX4u8sw/ct4borwYukmYXE_IvofPyQ",
                    DisplayName = "btnLoanApply",
                    Element = this,
                    ParentElement = _parentElementDescriptor,
                    Screen = screenDescriptor
                };
            }
        }
    }

    namespace _UiBank
    {
        public class __Loans : IScreenDescriptor
        {
            public IScreenDescriptorDefinition GetDefinition()
            {
                return _screenDescriptor;
            }

            private readonly ScreenDescriptorDefinition _screenDescriptor;

            public __Loans()
            {
                _screenDescriptor = new ScreenDescriptorDefinition
                {
                    Reference = "k43l0dCojUyB8MsEX4u8sw/OuyGy0a6Xk6QjlqOokH57w",
                    DisplayName = "Loans",
                    Screen = this
                };
                btnLoanApply = new _Implementation._UiBank._Loans.__btnLoanApply(this, null);
            }

            public _Implementation._UiBank._Loans.__btnLoanApply btnLoanApply { get; private set; }
        }
    }
}