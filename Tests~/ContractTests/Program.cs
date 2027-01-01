using System;
using System.Collections.Generic;
using Vurst.PluginSdk;

var order = new List<string>();
var stage = new PipelineStage<int>("level", x => { order.Add("action"); return x * 2; },
   new Func<int,int>[] { x => { order.Add("pre"); return x + 1; } },
   new Func<int,int>[] { x => { order.Add("post"); return x - 1; } });
var pipeline = new ServicePipeline<int>(new[] { stage, new PipelineStage<int>("skip", x => throw new Exception(), enabled: false),
    new PipelineStage<int>("next", x => { order.Add("next"); return x + 3; }) });
Require(pipeline.Execute(4) == 12, "pre/action/post/next values");
Require(string.Join(",",order) == "pre,action,post,next", "order and disabled stage");
Require(new ServicePipeline<int>(new[]{new PipelineStage<int>("b",x=>x*2),new PipelineStage<int>("a",x=>x+3)}).Execute(4)==11,"reorder");
try { _ = new ServicePipeline<int>(new[]{stage,stage}); throw new Exception("duplicate accepted"); }
catch (ArgumentException) {}
try
{
    _ = new ServicePipeline<int>(new[]{new PipelineStage<int>("fault",x=>throw new InvalidOperationException()),
        new PipelineStage<int>("never",x=>throw new Exception("executed after failure"))}).Execute(0);
    throw new Exception("failure swallowed");
}
catch (PipelineFailure e) { Require(e.StageId=="fault"&&e.Phase==PipelinePhase.Action&&e.InnerException is InvalidOperationException,"failure specificity"); }
var source = new byte[] { 1, 2, 3, 255 };
var frame = new CameraFrame(1,1,90,true,7,1.25,source);
source[0] = 9;
Require(frame.Rgba[0] == 1 && frame.RotationDegrees == 90 && frame.VerticallyMirrored &&
    frame.Sequence == 7 && frame.TimestampSeconds == 1.25, "camera immutable frame and metadata");
try { _ = new CameraFrame(1,1,0,false,0,0,new byte[3]); throw new Exception("bad camera buffer accepted"); }
catch (ArgumentException) {}
Console.WriteLine("7 SDK contract checks passed");
static void Require(bool ok,string message) { if(!ok) throw new Exception(message); }
