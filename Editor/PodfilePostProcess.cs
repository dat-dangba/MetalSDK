using UnityEditor;
using UnityEditor.Callbacks;
using System.IO;

public static class PodfilePostProcess
{
    [PostProcessBuild(45)] // chạy sau khi EDM4U generate Podfile
    public static void OnPostProcessBuild(BuildTarget target, string path)
    {
        if (target != BuildTarget.iOS) return;

        string podfilePath = Path.Combine(path, "Podfile");
        if (!File.Exists(podfilePath)) return;

        string content = File.ReadAllText(podfilePath);
        string postInstall = @"
post_install do |installer|
  installer.pods_project.targets.each do |target|
    target.build_configurations.each do |config|
      if config.build_settings['IPHONEOS_DEPLOYMENT_TARGET'].to_f < 15.0
        config.build_settings['IPHONEOS_DEPLOYMENT_TARGET'] = '15.0'
      end
    end
  end
end
";
        if (!content.Contains("post_install do |installer|"))
        {
            content += postInstall;
            File.WriteAllText(podfilePath, content);
        }
    }
}
