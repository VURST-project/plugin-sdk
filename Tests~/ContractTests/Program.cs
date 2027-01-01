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
var points = new SensingPoint[21];
var hand = new SensedHand(HandSide.Left, .8f, points);
points[0] = new SensingPoint(1, 1, 1);
var scores = new Dictionary<string,float> { ["jawOpen"] = .5f };
var sensing = new SensingFrame(7, 1.25, new[] { new SensingPoint(.5f,.5f,0) }, scores, new[]{hand});
scores["jawOpen"] = 1;
Require(sensing.HasFace && sensing.Expressions["jawOpen"] == .5f && sensing.Hands[0].Landmarks[0].X == 0, "sensing immutability");
var empty = new SensingFrame(8,2,null,null,null);
Require(!empty.HasFace && empty.Hands.Count == 0 && empty.Expressions.Count == 0, "empty detection clears stale tracking");
try { _ = new SensedHand(HandSide.Right, 1, new SensingPoint[20]); throw new Exception("invalid hand accepted"); }
catch (ArgumentException) {}
try { _ = new SensingFrame(0,0,null,new Dictionary<string,float>{{"jawOpen",1}},null); throw new Exception("expression without face accepted"); }
catch (ArgumentException) {}
Require(!sensing.HeadRotation.HasValue && !sensing.LeftEyeGaze.HasValue && !sensing.RightEyeGaze.HasValue, "legacy constructor leaves channels absent");
var rotation = new SensingRotation(0, 0, 0, 2);
var gaze = new SensingGaze(-.5f, .3f);
var channels = new SensingFrame(9,3,new[] {new SensingPoint(0,0,0)},null,null,rotation,gaze,null);
Require(channels.HeadRotation.Value.W == 1 && channels.LeftEyeGaze.Value.X == -.5f && !channels.RightEyeGaze.HasValue, "optional measured channels");
try { _ = new SensingRotation(0,0,0,0); throw new Exception("zero rotation accepted"); } catch (ArgumentException) {}
try { _ = new SensingRotation(float.NaN,0,0,1); throw new Exception("nonfinite rotation accepted"); } catch (ArgumentException) {}
try { _ = new SensingGaze(1.01f,0); throw new Exception("invalid gaze accepted"); } catch (ArgumentException) {}
try { _ = new SensingFrame(0,0,null,null,null,rotation,null,null); throw new Exception("pose without face accepted"); } catch (ArgumentException) {}
try { _ = new SensingFrame(0,0,null,null,null,null,gaze,null); throw new Exception("gaze without face accepted"); } catch (ArgumentException) {}
try { _ = new SensingFrame(0,0,new[]{new SensingPoint(0,0,0)},null,null,default(SensingRotation),null,null); throw new Exception("default rotation accepted"); } catch (ArgumentException) {}
Require(!empty.HasBody && !channels.HasBody && empty.Body == null, "legacy frames have no body");
var imageBody = new SensingBodyPoint[SensedBody.LandmarkCount];
var worldBody = new SensingBodyPoint[SensedBody.LandmarkCount];
imageBody[(int)BodyLandmark.LeftShoulder] = new SensingBodyPoint(new SensingPoint(.3f,.4f,-.1f),.9f,.8f);
worldBody[(int)BodyLandmark.LeftShoulder] = new SensingBodyPoint(new SensingPoint(-.15f,-.4f,.02f),.9f,null);
var body = new SensedBody(imageBody,worldBody);
imageBody[(int)BodyLandmark.LeftShoulder] = default;
var withBody = new SensingFrame(10,4,null,null,null,null,null,null,body);
Require(withBody.HasBody && !withBody.HasFace && withBody.Hands.Count == 0 &&
    withBody.Body.ImageLandmarks[(int)BodyLandmark.LeftShoulder].Point.X == .3f &&
    withBody.Body.WorldLandmarks[(int)BodyLandmark.LeftShoulder].Presence == null &&
    (int)BodyLandmark.RightFootIndex == 32, "body independence, immutable landmarks and index order");
try { _ = new SensedBody(new SensingBodyPoint[32],worldBody); throw new Exception("invalid body accepted"); } catch (ArgumentException) {}
try { _ = new SensingBodyPoint(default,1.1f); throw new Exception("invalid visibility accepted"); } catch (ArgumentException) {}
try { _ = new SensingBodyPoint(default,null,float.NaN); throw new Exception("invalid presence accepted"); } catch (ArgumentException) {}

Console.WriteLine("24 SDK contract checks passed");

static void Require(bool ok,string message) { if(!ok) throw new Exception(message); }
