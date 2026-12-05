using System;
using OneSpanSign.Sdk;
using OneSpanSign.Sdk.Builder;

namespace SDK.Examples
{
    public class ListTemplatesExample : SDKSample
    {
        private Page<DocumentPackage> templates;

        public Page<DocumentPackage> Templates
        {
            get
            {
                return templates;
            }
        }

        public static void Main (string[] args)
        {
            new ListTemplatesExample().Run();
        }

        override public void Execute()
        {
            templates = ossClient.PackageService.GetPackagesWithOptions(new PageRequest(0),
                PackageListOptionsBuilder.NewPackageListOptions().ForTemplates().WithVisibility(Visibility.SENDER).Build());
            Console.WriteLine("Templates = " + templates.Size);
        }
    }
}

