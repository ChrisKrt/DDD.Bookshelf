<script lang="ts">
    import { onMount, onDestroy } from "svelte";
    import ErrorBoundary from "./ErrorBoundary.svelte";
    import styles from "./MfeLoader.module.css";

    export let remoteName: string;
    export let module: string;
    export let fallbackName: string;
    export let params: any = {};

    let component: any = null;
    let loading = true;
    let error: Error | null = null;
    let mountPoint: HTMLDivElement;

    async function loadRemote() {
        try {
            loading = true;
            error = null;

            // @ts-ignore - Module federation dynamically loads remotes
            const remote = await import(
                /* @vite-ignore */ `${remoteName}/${module.replace("./", "")}`
            );
            component = remote.default;
            loading = false;
        } catch (err) {
            console.error(`Failed to load ${remoteName}/${module}:`, err);
            error = err as Error;
            loading = false;
        }
    }

    onMount(() => {
        loadRemote();
    });

    onDestroy(() => {
        component = null;
    });
</script>

<div class={styles.mfeContainer}>
    {#if loading}
        <div class={styles.loading}>
            <wa-spinner size="large" />
            <p>Loading {fallbackName}...</p>
        </div>
    {:else if error}
        <div class={styles.error}>
            <wa-alert variant="danger">
                <strong>Failed to load {fallbackName} module</strong>
                <p>{error.message}</p>
                <wa-button on:click={loadRemote} size="small">Retry</wa-button>
            </wa-alert>
        </div>
    {:else if component}
        <ErrorBoundary {fallbackName}>
            <svelte:component this={component} {params} />
        </ErrorBoundary>
    {/if}
</div>
