window.anatomyViewer = {
    scene: null,
    camera: null,
    renderer: null,
    controls: null,
    structures: {},
    centroids: {},
    dotNetRef: null,
    raycaster: new THREE.Raycaster(),
    mouse: new THREE.Vector2(),
    selectedId: null,
    clipPlane: null,

    init: function (canvasContainer, dotNetHelper) {
        if (!canvasContainer) return;
        this.dotNetRef = dotNetHelper;

        const width = canvasContainer.clientWidth || 600;
        const height = canvasContainer.clientHeight || 500;

        // 1. Scene & Camera
        this.scene = new THREE.Scene();
        this.scene.background = new THREE.Color(0xffffff);

        this.camera = new THREE.PerspectiveCamera(45, width / height, 0.1, 100);
        this.camera.position.set(0, 1, 6.5);

        // 2. Renderer
        this.renderer = new THREE.WebGLRenderer({ antialias: true, alpha: true });
        this.renderer.setSize(width, height);
        this.renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
        this.renderer.shadowMap.enabled = true;
        this.renderer.localClippingEnabled = true;

        canvasContainer.innerHTML = '';
        canvasContainer.appendChild(this.renderer.domElement);

        // 3. Orbit Controls
        this.controls = new THREE.OrbitControls(this.camera, this.renderer.domElement);
        this.controls.enableDamping = true;
        this.controls.dampingFactor = 0.05;
        this.controls.maxDistance = 12;
        this.controls.minDistance = 2.5;

        // 4. Studio Lighting (Clinical Studio Glow)
        const ambientLight = new THREE.AmbientLight(0xffffff, 0.7);
        this.scene.add(ambientLight);

        const keyLight = new THREE.DirectionalLight(0xffffff, 0.8);
        keyLight.position.set(5, 8, 6);
        this.scene.add(keyLight);

        const rimLight = new THREE.DirectionalLight(0x38bdf8, 0.6); // Cyan rim light
        rimLight.position.set(-6, -4, -4);
        this.scene.add(rimLight);

        // 5. Circular Dais Grid Stage (Matches Image 1)
        const stageGeo = new THREE.CylinderGeometry(2.8, 2.8, 0.1, 48);
        const stageMat = new THREE.MeshStandardMaterial({ color: 0xf1f5f9, roughness: 0.8 });
        const stage = new THREE.Mesh(stageGeo, stageMat);
        stage.position.y = -1.8;
        this.scene.add(stage);

        const ringGeo = new THREE.RingGeometry(2.9, 2.95, 64);
        const ringMat = new THREE.MeshBasicMaterial({ color: 0x38bdf8, side: THREE.DoubleSide });
        const ring = new THREE.Mesh(ringGeo, ringMat);
        ring.rotation.x = Math.PI / 2;
        ring.position.y = -1.74;
        this.scene.add(ring);

        // 6. Build High-Fidelity 3D Anatomical Heart Sub-structures
        this.buildHeartModel();

        // 7. Click Raycasting
        const self = this;
        this.renderer.domElement.addEventListener('pointerdown', (e) => self.onPointerDown(e, canvasContainer));

        // 8. Resize listener
        window.addEventListener('resize', () => {
            if (canvasContainer) {
                const w = canvasContainer.clientWidth;
                const h = canvasContainer.clientHeight;
                self.camera.aspect = w / h;
                self.camera.updateProjectionMatrix();
                self.renderer.setSize(w, h);
            }
        });

        // 9. Render loop
        function animate() {
            requestAnimationFrame(animate);
            self.controls.update();
            self.renderer.render(self.scene, self.camera);
        }
        animate();
    },

    buildHeartModel: function () {
        this.structures = {};
        this.centroids = {};

        const materials = {
            leftVentricle: new THREE.MeshStandardMaterial({ color: 0x9f1239, roughness: 0.35, metalness: 0.1 }),
            rightVentricle: new THREE.MeshStandardMaterial({ color: 0xbe123c, roughness: 0.35, metalness: 0.1 }),
            atria: new THREE.MeshStandardMaterial({ color: 0x881337, roughness: 0.4 }),
            aorta: new THREE.MeshStandardMaterial({ color: 0xf43f5e, roughness: 0.3 }),
            pulmonary: new THREE.MeshStandardMaterial({ color: 0x2563eb, roughness: 0.3 }),
            coronary: new THREE.MeshStandardMaterial({ color: 0x38bdf8, roughness: 0.2, emissive: 0x0284c7, emissiveIntensity: 0.3 })
        };

        // Left Ventricle (Apex & Thick Wall)
        const lvGeo = new THREE.SphereGeometry(0.85, 32, 24);
        lvGeo.scale(0.9, 1.3, 0.9);
        const lvMesh = new THREE.Mesh(lvGeo, materials.leftVentricle.clone());
        lvMesh.position.set(0.35, -0.4, 0.1);
        lvMesh.rotation.z = -0.25;
        this.registerPart("left-ventricle", lvMesh, new THREE.Vector3(0.5, -0.4, 0.2));

        // Right Ventricle (Anterior wall)
        const rvGeo = new THREE.SphereGeometry(0.75, 32, 24);
        rvGeo.scale(0.85, 1.15, 0.75);
        const rvMesh = new THREE.Mesh(rvGeo, materials.rightVentricle.clone());
        rvMesh.position.set(-0.4, -0.45, 0.25);
        rvMesh.rotation.z = 0.2;
        this.registerPart("right-ventricle", rvMesh, new THREE.Vector3(-0.6, -0.4, 0.3));

        // Atria Base (Left & Right Atria)
        const atriaGeo = new THREE.SphereGeometry(0.75, 32, 20);
        atriaGeo.scale(1.2, 0.65, 0.85);
        const atriaMesh = new THREE.Mesh(atriaGeo, materials.atria.clone());
        atriaMesh.position.set(0, 0.45, -0.15);
        this.registerPart("atria-base", atriaMesh, new THREE.Vector3(0, 0.6, -0.3));

        // Aorta & Aortic Arch
        const aortaCurve = new THREE.CubicBezierCurve3(
            new THREE.Vector3(0.1, 0.3, 0.1),
            new THREE.Vector3(0.2, 1.4, 0.1),
            new THREE.Vector3(-0.4, 1.4, -0.2),
            new THREE.Vector3(-0.4, 0.5, -0.3)
        );
        const aortaGeo = new THREE.TubeGeometry(aortaCurve, 32, 0.22, 16, false);
        const aortaMesh = new THREE.Mesh(aortaGeo, materials.aorta.clone());
        this.registerPart("aorta-arch", aortaMesh, new THREE.Vector3(0, 1.0, 0));

        // Pulmonary Artery Trunk
        const pulmCurve = new THREE.CubicBezierCurve3(
            new THREE.Vector3(-0.15, 0.2, 0.25),
            new THREE.Vector3(-0.1, 0.9, 0.2),
            new THREE.Vector3(0.3, 0.9, -0.1),
            new THREE.Vector3(0.5, 0.7, -0.3)
        );
        const pulmGeo = new THREE.TubeGeometry(pulmCurve, 32, 0.2, 16, false);
        const pulmMesh = new THREE.Mesh(pulmGeo, materials.pulmonary.clone());
        this.registerPart("pulmonary-trunk", pulmMesh, new THREE.Vector3(-0.2, 0.8, 0.3));

        // Coronary Artery System (Anterior Interventricular Branch)
        const coronaryCurve = new THREE.CubicBezierCurve3(
            new THREE.Vector3(0.05, 0.3, 0.8),
            new THREE.Vector3(0.0, -0.2, 0.85),
            new THREE.Vector3(0.15, -0.7, 0.65),
            new THREE.Vector3(0.3, -1.1, 0.2)
        );
        const coronaryGeo = new THREE.TubeGeometry(coronaryCurve, 28, 0.045, 12, false);
        const coronaryMesh = new THREE.Mesh(coronaryGeo, materials.coronary.clone());
        this.registerPart("coronary-system", coronaryMesh, new THREE.Vector3(0.2, -0.5, 0.9));
    },

    registerPart: function (id, mesh, centroidOffset) {
        mesh.name = id;
        mesh.userData = { id: id, basePosition: mesh.position.clone() };
        this.scene.add(mesh);
        this.structures[id] = mesh;
        this.centroids[id] = centroidOffset;
    },

    onPointerDown: function (event, container) {
        const rect = container.getBoundingClientRect();
        this.mouse.x = ((event.clientX - rect.left) / container.clientWidth) * 2 - 1;
        this.mouse.y = -((event.clientY - rect.top) / container.clientHeight) * 2 + 1;

        this.raycaster.setFromCamera(this.mouse, this.camera);
        const meshList = Object.values(this.structures).filter(m => m.visible);
        const intersects = this.raycaster.intersectObjects(meshList, true);

        if (intersects.length > 0) {
            const hit = intersects[0].object;
            const id = hit.userData.id;
            this.highlightStructure(id);
            if (this.dotNetRef) {
                this.dotNetRef.invokeMethodAsync('OnStructureSelectedFrom3D', id);
            }
        }
    },

    highlightStructure: function (id) {
        this.selectedId = id;
        for (const [key, mesh] of Object.entries(this.structures)) {
            if (key === id) {
                mesh.material.emissive = new THREE.Color(0x38bdf8);
                mesh.material.emissiveIntensity = 0.5;
            } else {
                mesh.material.emissive = new THREE.Color(0x000000);
                mesh.material.emissiveIntensity = 0.0;
            }
        }
    },

    isolateStructure: function (id) {
        for (const [key, mesh] of Object.entries(this.structures)) {
            mesh.visible = (key === id);
        }
        this.highlightStructure(id);
    },

    setLayerVisible: function (layerId, isVisible) {
        if (layerId === "vessels") {
            if (this.structures["aorta-arch"]) this.structures["aorta-arch"].visible = isVisible;
            if (this.structures["pulmonary-trunk"]) this.structures["pulmonary-trunk"].visible = isVisible;
        } else if (layerId === "coronary") {
            if (this.structures["coronary-system"]) this.structures["coronary-system"].visible = isVisible;
        } else if (layerId === "myocardium") {
            if (this.structures["left-ventricle"]) this.structures["left-ventricle"].visible = isVisible;
            if (this.structures["right-ventricle"]) this.structures["right-ventricle"].visible = isVisible;
            if (this.structures["atria-base"]) this.structures["atria-base"].visible = isVisible;
        }
    },

    setExplodeFactor: function (factor) {
        // Translates sub-parts outward from parent centroid
        for (const [key, mesh] of Object.entries(this.structures)) {
            const offset = this.centroids[key] || new THREE.Vector3(0, 0, 0);
            const base = mesh.userData.basePosition;
            mesh.position.x = base.x + offset.x * factor * 1.5;
            mesh.position.y = base.y + offset.y * factor * 1.5;
            mesh.position.z = base.z + offset.z * factor * 1.5;
        }
    },

    setClipPlaneEnabled: function (enabled) {
        if (enabled) {
            this.clipPlane = new THREE.Plane(new THREE.Vector3(0, 0, -1), 0.1);
            this.renderer.clippingPlanes = [this.clipPlane];
        } else {
            this.renderer.clippingPlanes = [];
            this.clipPlane = null;
        }
    },

    resetView: function () {
        for (const [key, mesh] of Object.entries(this.structures)) {
            mesh.visible = true;
            mesh.position.copy(mesh.userData.basePosition);
            mesh.material.emissive = new THREE.Color(0x000000);
            mesh.material.emissiveIntensity = 0.0;
        }
        this.setClipPlaneEnabled(false);
        this.camera.position.set(0, 1, 6.5);
        this.controls.target.set(0, 0, 0);
        this.controls.update();
    }
};