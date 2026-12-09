using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame
    {
        // Dense pictures need a readable worker even when a bead is only a few pixels wide.
        private float AntScale => .68f * Mathf.Pow(Cell / .235f, .19f);
        private float lastDelivery = -10f;
        internal float DeliveryPulse => 1f - Mathf.SmoothStep(0, 1, (waveTime - lastDelivery) / .38f);
        // The board clock stops on completion. Only a live delivery starts this
        // short presentation timer, which is deliberately absent from saves.
        private double postcardStart = double.NegativeInfinity;
        internal float PostcardSweep => (float)((Time.unscaledTimeAsDouble - postcardStart) / .32);
        private void ResetDeliveryPulse()
        {
            lastDelivery = -10f;
            postcardStart = double.NegativeInfinity;
        }

        private void AttachCargo(Worker worker)
        {
            var (row, column) = (worker.Delivery.Row, worker.Delivery.Column);
            batches[worker.Delivery.Crew].Take(beadIds[row,column]);
            var tile=GladeArt.Shape("Carried "+CrewNames[worker.Delivery.Crew]+" bead",tileRoot,tileMesh,
                picturePaint[worker.Pigment],BoardCell(row,column,.100f),Vector3.one,false);
            worker.Actor.Cargo = tile;
            worker.PickupPosition = tile.transform.position;
            worker.PickupRotation = tile.transform.rotation;
            tile.transform.SetParent(worker.Actor.Object.transform, true);

            // Double lip keeps even cream and cocoa visible against the shell and the mosaic.
            // Both layers follow the actual carried mesh, including after a checkpoint restore.
            worker.Actor.Rim=GladeArt.Shape("Cargo edge",tile.transform,tileMesh,antPaint[5],
                new Vector3(0,-.021f,0),new Vector3(1.31f,.40f,1.31f),false);
            GladeArt.Shape("Ivory lip",worker.Actor.Rim.transform,tileMesh,antPaint[6],
                new Vector3(0,.074f,0),new Vector3(.886f,.93f,.886f),false);
            worker.Actor.Rim.SetActive(false);
        }

        private bool MoveAnt(Worker worker, float delta, bool restoring=false)
        {
            float t = (waveTime - worker.Started) * WalkSpeed;
            float outLen = worker.Outbound.Length, inLen = worker.Inbound.Length, totalLen = outLen + inLen;
            bool loaded = t >= outLen;
            if (loaded && worker.Actor.Cargo == null)
            {
                navigation.Collect(worker.Delivery);
                AttachCargo(worker);dirty=true;
                if(!restoring)SoundBead(false);
            }

            if (t >= totalLen)
            {
                Tray.Arrive(worker.Slot);
                delivered.Add(worker.Delivery.Row*Width+worker.Delivery.Column);
                Progress=delivered.Count;dirty=true;
                if(Cleared)
                {
                    collectedMask|=1<<LevelIndex;
                    if(!restoring)CrazyPortal.HappyTime();
                    // Candy Heart reaches Cleared on delivery 49, including on replay.
                    if(LevelIndex==0 && !restoring && !ReducedMotion)
                        postcardStart=Time.unscaledTimeAsDouble;
                }
                if(!restoring)SoundBead(true);
                lastDelivery=waveTime;
                if (!ReducedMotion) Pop(picturePaint[worker.Pigment]);
                Retire(worker.Actor);
                return true;
            }

            float since = (t - outLen) / WalkSpeed;
            float scale = AntScale;
            float reach = Mathf.SmoothStep(0, 1, (since + .22f) / .22f) * (1 - Mathf.SmoothStep(0, 1, since / .22f));
            float pivot = Mathf.SmoothStep(0, 1, since / .25f);
            Vector3 target = board.TransformPoint(BoardCell(worker.Delivery.Row, worker.Delivery.Column, TraySurface));
            Vector3 pickEnd = worker.Outbound.Sample(outLen);
            Vector3 look = Vector3.ProjectOnPlane(target - pickEnd, Vector3.up).normalized;
            if (look.sqrMagnitude < .000001f) look = Vector3.back;

            Vector3 position, travelDir;
            float emerge, hatchPinch, pitchOffset;
            if (!loaded)
            {
                float d = t;
                position = worker.Outbound.Sample(d);
                travelDir = worker.Outbound.Sample(Mathf.Min(outLen, d + .08f))
                          - worker.Outbound.Sample(Mathf.Max(0, d - .08f));
                emerge = Mathf.Lerp(.76f, 1f, Mathf.SmoothStep(0f, 1f, d / .45f));
                hatchPinch = Mathf.SmoothStep(0f, 1f, (d - .35f) / .45f);
                float climb = d < .56f ? Mathf.Sin((d / .56f) * Mathf.PI) : 0f;
                pitchOffset = -24f * climb;
            }
            else
            {
                float inDist = t - outLen;
                float remain = inLen - inDist;
                position = worker.Inbound.Sample(inDist);
                travelDir = worker.Inbound.Sample(Mathf.Min(inLen, inDist + .08f))
                          - worker.Inbound.Sample(Mathf.Max(0, inDist - .08f));
                emerge = Mathf.SmoothStep(.18f, 1f, remain / .42f);
                hatchPinch = Mathf.SmoothStep(0f, 1f, (remain - .25f) / .45f);
                float dive = remain < .45f ? 1f - remain / .45f : 0f;
                pitchOffset = 20f * dive;
            }

            travelDir.y = 0;
            if (travelDir.sqrMagnitude < .000001f) travelDir = loaded ? Vector3.forward : Vector3.back;
            travelDir.Normalize();
            var facing = Quaternion.Slerp(Quaternion.LookRotation(look),
                Quaternion.LookRotation(travelDir), loaded ? pivot : 1f - reach);

            // Offset outbound and returning ants laterally on shared lanes while centering strictly at holes.
            float nearHole = 1f - hatchPinch;
            float lane = Mathf.Lerp(Mathf.Min(Cell * .34f, scale * .30f), scale * .48f, nearHole) * hatchPinch * emerge * (1f - reach);
            Vector3 latDir = loaded ? -travelDir : travelDir;
            position += Vector3.Cross(Vector3.up, latDir) * lane * (1f - 2f * pivot);
            position += look * reach * Mathf.Max(0f, Cell * .68f - scale * .28f);
            Transform actor = worker.Actor.Object.transform;
            actor.position = position;
            actor.localScale = Vector3.one * (scale * emerge);
            actor.rotation = facing;
            worker.Actor.Pose.localRotation = ReducedMotion ? Quaternion.identity :
                Quaternion.Euler(pitchOffset + 22f * reach - 9f * Mathf.Sin(pivot * Mathf.PI), 0f, 0f);
            worker.Actor.Pose.localPosition = ReducedMotion ? Vector3.zero : Vector3.down * (.045f * reach);

            if(loaded)
            {
                Transform cargo=worker.Actor.Cargo.transform;
                float lift=Mathf.SmoothStep(0,1,since/.28f);
                // Keep the direct transfer from mosaic to ant and the contrasting
                // cargo rim. Only the overshoot and decorative sway are optional.
                float bounce=ReducedMotion ? 0 : Mathf.Sin(Mathf.PI*lift);
                float bob=ReducedMotion ? 0 : .025f*Mathf.Sin(since*15);
                float sway=ReducedMotion ? 0 : 5*Mathf.Sin(since*7);
                // Seat the cargo behind the face. Compensate vertical parallax at tilted
                // camera angles so a returning ant remains visible even when heading up.
                float height=.66f+bob;
                Vector3 view=gladeCamera.transform.forward;
                Vector3 parallax=-Vector3.ProjectOnPlane(view,Vector3.up)/Mathf.Max(.5f,-view.y);
                Vector3 mount=actor.TransformPoint(new Vector3(.04f,height,-.49f))
                    + parallax*((height-.34f)*scale*emerge);
                cargo.position=Vector3.Lerp(worker.PickupPosition,mount,lift)
                    + (Vector3.up*.52f+Vector3.back*.14f)*(bounce*scale);
                cargo.rotation=Quaternion.Slerp(worker.PickupRotation,
                    Quaternion.Euler(-9+17*bounce,12+sway,-8-17*bounce),lift);
                float loadWidth=Mathf.Lerp(.80f,.60f,Mathf.InverseLerp(.24f,.85f,Cell));
                float size=Mathf.Lerp(Cell,loadWidth*scale*emerge,Mathf.Sqrt(lift))*(1+.08f*bounce);
                float thickness=Mathf.Lerp(1,Mathf.Min(1,Cell/.42f),lift);
                cargo.localScale=new Vector3(1,thickness,1)*(size/(Cell*scale*emerge));
                if(worker.Actor.Rim.activeSelf!=(lift>.18f))worker.Actor.Rim.SetActive(lift>.18f);
            }
            return false;
        }

        private Material[] AntMaterials(char pigment)
        {
            if (tintedAntPaint.TryGetValue(pigment, out var shell)) return shell;
            shell = (Material[])antPaint.Clone();
            ColorUtility.TryParseHtmlString(CrewColors[BerryPicture.Symbols.IndexOf(pigment)],out Color color);
            for (int part = 0; part < 4; part++)
                shell[part] = new Material(antPaint[part])
                    { color = Color.Lerp(color, new Color(0.13f, 0.10f, 0.18f), 0.10f + part * 0.27f) };
            tintedAntPaint.Add(pigment, shell);
            return shell;
        }

        private Actor CreateAnt(float scale, char? pigment = null)
        {
            GameObject anchor = GladeArt.Node("Walking ant", colony, Vector3.zero);
            Transform pose=GladeArt.Node("Pickup lean",anchor.transform,Vector3.zero).transform;
            GameObject ant = Instantiate(antPrefab, pose);
            MeshRenderer[] meshes = ant.GetComponentsInChildren<MeshRenderer>();
            if (antModelScale == 0 && meshes.Length > 0)
            {
                // Keep Blender's imported transforms under a separate movement pivot.
                Bounds bounds = meshes[0].bounds;
                for (int index = 1; index < meshes.Length; index++)
                    bounds.Encapsulate(meshes[index].bounds);
                float importedWidth = Mathf.Max(bounds.size.x, bounds.size.z);
                antModelScale = 1.14f / Mathf.Max(importedWidth, 0.0001f);
                antModelOffset = -new Vector3(bounds.center.x, bounds.min.y, bounds.center.z) * antModelScale;
                Debug.Log("Ant model normalized from " + bounds.size + " to 1.14 m wide.");
            }
            ant.transform.localPosition = ant.transform.localPosition * antModelScale + antModelOffset;
            ant.transform.localScale *= antModelScale;
            FitFace(meshes,ant.transform);
            anchor.transform.localScale = Vector3.one * scale;

            Material[] shell = pigment.HasValue ? AntMaterials(pigment.Value) : antPaint;
            foreach (MeshRenderer mesh in meshes)
            {
                string name = mesh.gameObject.name.ToLowerInvariant();
                int material = name.Contains("glint") ? 6 : name.Contains("eye") ? 4 :
                    name.Contains("pupil") || name.Contains("smile") ? 5 :
                    name.Contains("tip") ? 7 : name.Contains("seam") || name.Contains("thorax") ? 2 :
                    name.Contains("upper") || name.Contains("antenna") || name.Contains("waist") ? 3 :
                    name.Contains("abdomen") || name.Contains("cheek") ? 1 : 0;
                mesh.sharedMaterial = shell[material];
            }
            AnimationState gait = null;
            if (walkCycle != null)
            {
                Animation player = ant.GetComponent<Animation>() ?? ant.AddComponent<Animation>();
                player.AddClip(walkCycle, "Walk");
                player["Walk"].wrapMode = WrapMode.Loop;
                gait=player["Walk"]; gait.speed=OverlayOpen ? 0 : GaitSpeed;
                player.Play("Walk");
            }
            return new Actor(anchor,pose,gait);
        }

        // Reuse the original animated head, eyes and antennae. Place the eye meshes
        // higher on the dome in the normalized rig so they read from overhead too.
        private static void FitFace(MeshRenderer[] meshes,Transform model)
        {
            Transform head=null,abdomen=null;
            foreach(var mesh in meshes){
                string name=mesh.name.ToLowerInvariant();
                if(name.Contains("head") && name.Contains("shell"))head=mesh.transform;
                if(name=="abdomen")abdomen=mesh.transform;
            }
            if(head==null || abdomen==null)return;
            Vector3 forward=Vector3.ProjectOnPlane(head.position-abdomen.position,Vector3.up).normalized;
            Quaternion align=Quaternion.FromToRotation(forward,Vector3.forward);
            model.position=model.parent.position+align*(model.position-model.parent.position);
            model.rotation=align*model.rotation;
            Vector3 center=head.position;
            head.localScale*=1.14f;
            foreach(var mesh in meshes){
                Transform part=mesh.transform;
                string name=mesh.name.ToLowerInvariant();
                float side=part.position.x>=center.x ? 1 : -1;
                if(name.Contains("eye")){
                    part.position=center+new Vector3(side*.111f,.153f,.077f);
                    part.localScale*=1.13f;
                }else if(name.Contains("pupil")){
                    part.position=center+new Vector3(side*.109f,.238f,.098f);
                    var axes=part.localScale;
                    float span=Mathf.Max(axes.x,Mathf.Max(axes.y,axes.z));
                    part.localScale=Vector3.Max(axes,Vector3.one*(span*.78f))*1.34f;
                }else if(name.Contains("glint")){
                    part.position=center+new Vector3(side*.109f-.016f,.312f,.113f);
                    part.localScale*=1.24f;
                }else if(name.Contains("antenna tip"))part.localScale*=1.42f;
            }
        }

        private void Retire(Actor worker)
        {
            worker.Object.SetActive(false);
            Destroy(worker.Object);
        }

        private void Pop(Material paintColor)
        {
            Vector3 origin = new(0f, 0.16f, NestZ);
            for (int index = 0; index < 6; index++)
            {
                float angle = (index+.5f)*Mathf.PI/3f;
                Vector3 velocity = new(Mathf.Cos(angle)*1.4f,1.2f,Mathf.Sin(angle)*.82f);
                GameObject fleck = GladeArt.Shape("Ceramic dust", transform, sparkMesh, index%3==0 ? antPaint[6] : index%3==1 ? antPaint[7] : paintColor,
                    origin + Vector3.up * .12f + velocity*.14f, Vector3.one, false);
                fleck.transform.rotation=Quaternion.Euler(0,45,0);
                particles.Add(new Particle(fleck, velocity));
            }
        }

        private void TickParticles(float delta)
        {
            for (int index = particles.Count - 1; index >= 0; index--)
            {
                Particle mote = particles[index];
                mote.Age += delta;
                if (mote.Age >= 0.41f)
                {
                    Destroy(mote.Object);
                    particles.RemoveAt(index);
                    continue;
                }
                mote.Object.transform.position += (mote.Velocity - Vector3.up * (mote.Age * 3.8f)) * delta;
                mote.Object.transform.localScale = Vector3.one * (2.9f * (1 - mote.Age / 0.41f));
            }
        }

        private sealed class Actor
        {
            internal readonly GameObject Object;
            internal readonly Transform Pose;
            internal GameObject Cargo, Rim;
            internal readonly AnimationState Gait;
            internal Actor(GameObject instance,Transform pose,AnimationState gait) => (Object,Pose,Gait)=(instance,pose,gait);
        }

        private sealed class Worker
        {
            internal readonly int Slot;
            internal readonly MosaicRoutes.Delivery Delivery;
            internal readonly char Pigment;
            internal readonly float Started;
            internal readonly Route Outbound, Inbound;
            internal readonly Actor Actor;
            internal Vector3 PickupPosition;
            internal Quaternion PickupRotation;
            internal Worker(int slot, MosaicRoutes.Delivery delivery, char pigment, float started, Route outbound, Route inbound, Actor actor) =>
                (Slot, Delivery, Pigment, Started, Outbound, Inbound, Actor) = (slot, delivery, pigment, started, outbound, inbound, actor);
        }

        private sealed class Particle
        {
            internal readonly GameObject Object;
            internal readonly Vector3 Velocity;
            internal float Age;
            internal Particle(GameObject instance, Vector3 velocity) => (Object, Velocity) = (instance, velocity);
        }

    }
}
