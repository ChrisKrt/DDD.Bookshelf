<script lang="ts">
    import { Route } from "svelte-routing";
    import Navigation from "./Navigation.svelte";
    import Home from "../pages/Home.svelte";
    import MfeLoader from "./MfeLoader.svelte";
    import ErrorBoundary from "./ErrorBoundary.svelte";
    import styles from "./Layout.module.css";
</script>

<div class={styles.layout}>
    <Navigation />
    <main class={styles.main}>
        <ErrorBoundary>
            <Route path="/" component={Home} />
            <Route path="/orders/*" let:params>
                <MfeLoader
                    remoteName="ordersApp"
                    module="./OrdersModule"
                    fallbackName="Orders"
                    {params}
                />
            </Route>
        </ErrorBoundary>
    </main>
</div>
