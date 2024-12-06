using System.Collections.Generic;

namespace Edgar.Unity
{
    public class PlatformerGenerator : DungeonGeneratorBase
    {
        protected override IPipelineTask<DungeonGeneratorPayload> GetPostProcessingTask()
        {
            var customPostProcessTasks = !DisableCustomPostProcessing
                ? CustomPostProcessTasks
                : new List<DungeonGeneratorPostProcessBase>();
            return new PostProcessTask(PostProcessConfig, () => new PlatformerTilemapLayersHandler(), customPostProcessTasks);
        }

        protected override IPipelineTask<DungeonGeneratorPayload> GetGeneratorTask()
        {
            return new PlatformerGeneratorTask(GeneratorConfig);
        }
    }
}