using System;
using System.Collections.Generic;
using System.Data;
using UiPath.Activities.System.Jobs.Coded;
using UiPath.CodedWorkflows;
using UiPath.Core;
using UiPath.Core.Activities.Storage;
using UiPath.Orchestrator.Client.Models;
using UiPath.UIAutomationNext.API.Contracts;
using UiPath.UIAutomationNext.API.Models;
using UiPath.UIAutomationNext.Enums;

namespace UIPath_code_path
{
    public partial class CodedWorkflow : CodedWorkflowBase
    {
        private Lazy<global::UIPath_code_path.WorkflowRunnerService> _workflowRunnerServiceLazy;
        private Lazy<ConnectionsManager> _connectionsManagerLazy;
        private Lazy<global::UiPath.UIAutomation.Activities.DesignExperience.WorkflowRunnerService> _uiPathUIAutomationActivitiesDesignExperienceLazy;
        public CodedWorkflow()
        {
            _ = new System.Type[]
            {
                typeof(UiPath.Core.Activities.API.ISystemService),
                typeof(UiPath.UIAutomationNext.API.Contracts.IUiAutomationAppService)
            };
            _workflowRunnerServiceLazy = new Lazy<global::UIPath_code_path.WorkflowRunnerService>(() => new global::UIPath_code_path.WorkflowRunnerService(this.services));
#pragma warning disable
            _connectionsManagerLazy = new Lazy<ConnectionsManager>(() => new ConnectionsManager(serviceContainer));
#pragma warning restore
            _uiPathUIAutomationActivitiesDesignExperienceLazy = new Lazy<global::UiPath.UIAutomation.Activities.DesignExperience.WorkflowRunnerService>(() => new global::UiPath.UIAutomation.Activities.DesignExperience.WorkflowRunnerService(this.services));
        }

        protected global::UIPath_code_path.WorkflowRunnerService workflows => _workflowRunnerServiceLazy.Value;
        protected ConnectionsManager connections => _connectionsManagerLazy.Value;
#pragma warning disable
        protected UiPath.Core.Activities.API.ISystemService system { get => serviceContainer.Resolve<UiPath.Core.Activities.API.ISystemService>() ; }
#pragma warning restore
#pragma warning disable
        protected UiPath.UIAutomationNext.API.Contracts.IUiAutomationAppService uiAutomation { get => serviceContainer.Resolve<UiPath.UIAutomationNext.API.Contracts.IUiAutomationAppService>() ; }
#pragma warning restore
        protected global::UiPath.UIAutomation.Activities.DesignExperience.WorkflowRunnerService uiPathUIAutomationActivitiesDesignExperience => _uiPathUIAutomationActivitiesDesignExperienceLazy.Value;
    }
}