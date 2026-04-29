<script lang="ts">
    import { Router } from "svelte-routing";
    import Layout from "./components/Layout.svelte";
    import { authStore } from "./stores/auth";

    // Initialize auth on app load
    import { onMount } from "svelte";

    onMount(() => {
        authStore.initialize();
    });
</script>

<Router>
    <Layout />
</Router>
