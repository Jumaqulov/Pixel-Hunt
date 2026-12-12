using System.Collections.Generic;
using UnityEngine;

namespace MosaicBurrow
{
    public sealed partial class BurrowGame
    {
        private const int MaxActiveParticles = 60;
        private readonly Stack<Actor> antPool = new();
        private readonly Stack<Particle> particlePool = new();

        // Dense pictures need a readable worker even when a bead is only a few pixels wide.
        private float AntScale => .68f * Mathf.Pow(Cell / .235f, .19f);
        private float lastDelivery = -10f;
        internal float DeliveryPulse => 1f - Mathf.SmoothStep(0, 1, (waveTime - lastDelivery) / .38f);
        // A live delivery arms one sweep. Building the first full-size card can
        // take most of the 320 ms on mobile, so start it after the first paint.
        private const double WaitingForPostcard = double.PositiveInfinity;
        private double postcardStart = double.NegativeInfinity;
        internal float PostcardSweep => postcardStart == WaitingForPostcard ? 0f
            : (float)((Time.realtimeSinceStartupAsDouble - postcardStart) / .32);
        internal void PostcardPainted()
        {
            if (postcardStart == WaitingForPostcard)
                postcardStart = Time.realtimeSinceStartupAsDouble;
        }
        private void ResetDeliveryPulse()
        {
            lastDelivery = -10f;
            postcardStart = double.NegativeInfinity;
        }

        private void AttachCargo(Worker worker)
        {
            var (row, column) = (worker.Delivery.Row, worker.Delivery.Column);
            batches[worker.Delivery.Crew].Take(beadIds[row,column]);
            Actor actor = worker.Actor;
            actor.CargoFilter.sharedMesh = tileMesh;
            actor.RimFilter.sharedMesh = tileMesh;
            actor.LipFilter.sharedMesh = tileMesh;
            Material glaze = picturePaint[worker.Pigment];
            actor.CargoRenderer.sharedMaterial = glaze;
            actor.LipRenderer.sharedMaterial = worker.Pigment is 'N' or 'K' ? glaze : antPaint[6];

            worker.PickupPosition = board.TransformPoint(BoardCell(row, column, .100f));
            worker.PickupRotation = board.rotation;
            Transform cargo = actor.CargoRoot.transform;
            cargo.position = worker.PickupPosition;
            cargo.rotation = worker.PickupRotation;
            cargo.localScale = Vector3.one / Mathf.Max(0.0001f, actor.Object.transform.localScale.x);

            actor.Rim.SetActive(false);
            actor.CargoRoot.SetActive(true);
            actor.HasCargo = true;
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
                if(!restoring && (!savedCarrying || Progress+2>=Total))saveImmediate=true;
                if(!restoring)SoundBead(false);
            }

            if (t >= totalLen)
            {
                delivered.Add(worker.Delivery.Row*Width+worker.Delivery.Column);
                Progress=delivered.Count;dirty=true;
                if(!restoring)
                {
                    deliveriesSinceSave++;
                    if(Cleared || savedProgress==0 || (workers.Count<=1 && pending.Count==0))saveImmediate=true;
                }
                if(Cleared)
                {
                    bool firstClear = !Collected(LevelIndex);
                    collectedMask|=1L<<LevelIndex;
                    if(!restoring)
                    {
                        LastEarnedStars=StarLedger.ComputeEarned((failedMask & (1L<<LevelIndex))!=0,hintUsed);
                        starLedger=starLedger.RecordClear(LevelIndex,LastEarnedStars);
                        failedMask&=~(1L<<LevelIndex);
                        // Reserve platform confetti for the first picture and newly completed album pages.
                        if (firstClear && (LevelIndex == 0 || (LevelIndex + 1) % 10 == 0))
                            CrazyPortal.HappyTime();
                    }
                    if(!restoring && !ReducedMotion)
                        postcardStart=WaitingForPostcard;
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
                // Keep the direct transfer from mosaic to ant. Only the
                // overshoot and decorative sway are optional.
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
                // Rotate in the plane of the bead so its face keeps the same
                // lighting as the mosaic throughout the lift and return.
                cargo.rotation=worker.PickupRotation*Quaternion.AngleAxis((12f+sway)*lift,Vector3.up);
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
            bool white = pigment == 'W';
            Color shade = white ? new Color(.82f, .82f, .82f) : new Color(.13f, .10f, .18f);
            // White shells keep a little contrast for seams and limbs without taking on the dark crew shade.
            for (int part = 0; part < 4; part++)
                shell[part] = new Material(antPaint[part])
                    { color = Color.Lerp(color, shade, white ? part / 3f : .10f + part * .27f) };
            tintedAntPaint.Add(pigment, shell);
            return shell;
        }

        private Actor CreateAnt(float scale, char? pigment = null)
        {
            Actor actor;
            if (antPool.Count > 0)
            {
                actor = antPool.Pop();
            }
            else
            {
                GameObject anchor = GladeArt.Node("Walking ant", colony, Vector3.zero);
                Transform pose = GladeArt.Node("Pickup lean", anchor.transform, Vector3.zero).transform;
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
                FitFace(meshes, ant.transform);

                int[] slots = new int[meshes.Length];
                for (int i = 0; i < meshes.Length; i++)
                {
                    string name = meshes[i].gameObject.name.ToLowerInvariant();
                    slots[i] = name.Contains("glint") ? 6 : name.Contains("eye") ? 4 :
                        name.Contains("pupil") || name.Contains("smile") ? 5 :
                        name.Contains("tip") ? 7 : name.Contains("seam") || name.Contains("thorax") ? 2 :
                        name.Contains("upper") || name.Contains("antenna") || name.Contains("waist") ? 3 :
                        name.Contains("abdomen") || name.Contains("cheek") ? 1 : 0;
                }

                Animation player = null;
                AnimationState gait = null;
                if (walkCycle != null)
                {
                    player = ant.GetComponent<Animation>() ?? ant.AddComponent<Animation>();
                    player.AddClip(walkCycle, "Walk");
                    player["Walk"].wrapMode = WrapMode.Loop;
                    gait = player["Walk"];
                }

                GameObject cargoRoot = GladeArt.Shape("Carried bead", anchor.transform, null, null, Vector3.zero, Vector3.one, false);
                // The dark outside edge keeps the load readable against the mosaic.
                GameObject rim = GladeArt.Shape("Cargo edge", cargoRoot.transform, null, antPaint[5],
                    new Vector3(0, -.021f, 0), new Vector3(1.31f, .40f, 1.31f), false);
                GameObject lip = GladeArt.Shape("Cargo lip", rim.transform, null, null,
                    new Vector3(0, .074f, 0), new Vector3(.886f, .93f, .886f), false);
                var cargoRenderer=cargoRoot.GetComponent<MeshRenderer>();
                var lipRenderer=lip.GetComponent<MeshRenderer>();
                cargoRenderer.receiveShadows=false;
                lipRenderer.receiveShadows=false;
                rim.SetActive(false);
                cargoRoot.SetActive(false);

                actor = new Actor(anchor, pose, player, gait, meshes, slots,
                    cargoRoot, rim,
                    cargoRoot.GetComponent<MeshFilter>(), rim.GetComponent<MeshFilter>(), lip.GetComponent<MeshFilter>(),
                    cargoRenderer, lipRenderer);
            }

            actor.HasCargo = false;
            actor.Rim.SetActive(false);
            actor.CargoRoot.SetActive(false);
            actor.Pose.localPosition = Vector3.zero;
            actor.Pose.localRotation = Quaternion.identity;
            actor.Object.transform.localRotation = Quaternion.identity;
            actor.Object.transform.localScale = Vector3.one * scale;

            Material[] shell = pigment.HasValue ? AntMaterials(pigment.Value) : antPaint;
            for (int i = 0; i < actor.Renderers.Length; i++)
                actor.Renderers[i].sharedMaterial = shell[actor.MaterialSlots[i]];

            actor.Object.SetActive(true);
            if (actor.Player != null && actor.Gait != null)
            {
                actor.Gait.time = 0f;
                actor.Gait.speed = OverlayOpen ? 0 : GaitSpeed;
                actor.Player.Play("Walk");
                actor.Player.Sample();
            }
            return actor;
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
            if (worker == null) return;
            worker.HasCargo = false;
            worker.Rim.SetActive(false);
            worker.CargoRoot.SetActive(false);
            worker.CargoFilter.sharedMesh = null;
            worker.RimFilter.sharedMesh = null;
            worker.LipFilter.sharedMesh = null;
            worker.Object.SetActive(false);
            antPool.Push(worker);
        }

        private void Pop(Material paintColor)
        {
            if (particles.Count >= MaxActiveParticles) return;
            Vector3 origin = new(0f, 0.16f, NestZ);
            int burst = (EffectiveFast && Total >= 900) ? 2 : 6;
            for (int index = 0; index < burst; index++)
            {
                if (particles.Count >= MaxActiveParticles) break;
                float angle = (index+.5f)*Mathf.PI/3f;
                Vector3 velocity = new(Mathf.Cos(angle)*1.4f,1.2f,Mathf.Sin(angle)*.82f);
                Material mat = index%3==0 ? antPaint[6] : index%3==1 ? antPaint[7] : paintColor;
                Vector3 pos = origin + Vector3.up * .12f + velocity*.14f;
                Particle mote;
                if (particlePool.Count > 0)
                {
                    mote = particlePool.Pop();
                    mote.Renderer.sharedMaterial = mat;
                    mote.Velocity = velocity;
                    mote.Age = 0f;
                    Transform t = mote.Object.transform;
                    t.position = pos;
                    t.rotation = Quaternion.Euler(0, 45, 0);
                    t.localScale = Vector3.one;
                    mote.Object.SetActive(true);
                }
                else
                {
                    GameObject fleck = GladeArt.Shape("Ceramic dust", transform, sparkMesh, mat,
                        pos, Vector3.one, false);
                    fleck.transform.rotation = Quaternion.Euler(0, 45, 0);
                    mote = new Particle(fleck, fleck.GetComponent<MeshRenderer>(), velocity);
                }
                particles.Add(mote);
            }
        }

        private void RecycleParticle(Particle mote)
        {
            mote.Object.SetActive(false);
            particlePool.Push(mote);
        }

        internal void ClearParticles()
        {
            for (int i = 0; i < particles.Count; i++) RecycleParticle(particles[i]);
            particles.Clear();
        }

        private void TickParticles(float delta)
        {
            for (int index = particles.Count - 1; index >= 0; index--)
            {
                Particle mote = particles[index];
                mote.Age += delta;
                if (mote.Age >= 0.41f)
                {
                    RecycleParticle(mote);
                    particles.RemoveAt(index);
                    continue;
                }
                mote.Object.transform.position += (mote.Velocity - Vector3.up * (mote.Age * 3.8f)) * delta;
                mote.Object.transform.localScale = Vector3.one * (2.9f * (1 - mote.Age / 0.41f));
            }
        }

        private sealed class Actor
        {
            internal readonly GameObject Object, CargoRoot, Rim;
            internal readonly Transform Pose;
            internal readonly Animation Player;
            internal readonly AnimationState Gait;
            internal readonly MeshRenderer[] Renderers;
            internal readonly int[] MaterialSlots;
            internal readonly MeshFilter CargoFilter, RimFilter, LipFilter;
            internal readonly MeshRenderer CargoRenderer, LipRenderer;
            internal bool HasCargo;
            internal GameObject Cargo => HasCargo ? CargoRoot : null;
            internal Actor(GameObject instance, Transform pose, Animation player, AnimationState gait,
                MeshRenderer[] renderers, int[] materialSlots,
                GameObject cargoRoot, GameObject rim,
                MeshFilter cargoFilter, MeshFilter rimFilter, MeshFilter lipFilter,
                MeshRenderer cargoRenderer, MeshRenderer lipRenderer)
            {
                Object = instance; Pose = pose; Player = player; Gait = gait;
                Renderers = renderers; MaterialSlots = materialSlots;
                CargoRoot = cargoRoot; Rim = rim;
                CargoFilter = cargoFilter; RimFilter = rimFilter; LipFilter = lipFilter;
                CargoRenderer = cargoRenderer; LipRenderer = lipRenderer;
            }
        }

        private sealed class Worker
        {
            internal readonly int Slot, Order;
            internal readonly MosaicRoutes.Delivery Delivery;
            internal readonly char Pigment;
            internal readonly float Started;
            internal readonly Route Outbound, Inbound;
            internal readonly Actor Actor;
            internal Vector3 PickupPosition;
            internal Quaternion PickupRotation;
            internal Worker(int slot, int order, MosaicRoutes.Delivery delivery, char pigment, float started, Route outbound, Route inbound, Actor actor) =>
                (Slot, Order, Delivery, Pigment, Started, Outbound, Inbound, Actor) = (slot, order, delivery, pigment, started, outbound, inbound, actor);
        }

        private sealed class Particle
        {
            internal readonly GameObject Object;
            internal readonly MeshRenderer Renderer;
            internal Vector3 Velocity;
            internal float Age;
            internal Particle(GameObject instance, MeshRenderer renderer, Vector3 velocity) => (Object, Renderer, Velocity) = (instance, renderer, velocity);
        }

    }
}
