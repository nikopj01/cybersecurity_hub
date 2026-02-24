import { useState } from "react";
import { Button } from "../components/ui/Button";
import { Card } from "../components/ui/Card";
import { useAddTechStack, useDeleteTechStack, useTechStacks } from "../hooks/usePortalData";
import { techCatalog } from "../lib/techCatalog";

export function TechStackPage() {
  const [name, setName] = useState(techCatalog[0]?.name ?? "");
  const [vendor, setVendor] = useState(techCatalog[0]?.vendor ?? "");
  const [product, setProduct] = useState(techCatalog[0]?.product ?? "");
  const [version, setVersion] = useState(techCatalog[0]?.versions[0] ?? "");
  const techStacks = useTechStacks();
  const addTechStack = useAddTechStack();
  const deleteTechStack = useDeleteTechStack();
  const catalogVendors = Array.from(new Set(techCatalog.map((x) => x.vendor)));
  const productOptions = Array.from(new Set(techCatalog.filter((x) => x.vendor === vendor).map((x) => x.product)));
  const currentEntry = techCatalog.find((x) => x.vendor === vendor && x.product === product);
  const nameOptions = Array.from(
    new Set(
      techCatalog
        .filter((x) => x.vendor === vendor && x.product === product)
        .map((x) => x.name)
    )
  );
  const versionOptions = currentEntry?.versions ?? [];

  return (
    <div className="space-y-6">
      <Card title="Tech Stack Configuration" subtitle="Choose from maintained platform catalog for accurate matching">
        <form
          className="grid grid-cols-1 gap-3 md:grid-cols-2"
          onSubmit={async (event) => {
            event.preventDefault();

            const isKnown = techCatalog.some(
              (item) =>
                item.vendor === vendor &&
                item.product === product &&
                item.name === name &&
                (version.trim().length === 0 || item.versions.includes(version))
            );
            if (!isKnown) {
              return;
            }

            await addTechStack.mutateAsync({ name, vendor, product, version });
            setVersion(versionOptions[0] ?? "");
          }}
        >
          <label className="space-y-1">
            <span className="text-xs uppercase tracking-[0.16em] text-slate-400">Vendor</span>
          <input
            list="vendor-options"
            value={vendor}
            onChange={(e) => {
              const nextVendor = e.target.value;
              setVendor(nextVendor);
              const nextProduct = techCatalog.find((x) => x.vendor === nextVendor)?.product ?? "";
              setProduct(nextProduct);
              const nextName = techCatalog.find((x) => x.vendor === nextVendor && x.product === nextProduct)?.name ?? "";
              setName(nextName);
              const nextVersion = techCatalog.find((x) => x.vendor === nextVendor && x.product === nextProduct)?.versions[0] ?? "";
              setVersion(nextVersion);
            }}
            className="rounded-md border border-slate-700 bg-slate-950 px-3 py-2"
            placeholder="Search vendor"
            required
          />
          </label>
          <label className="space-y-1">
            <span className="text-xs uppercase tracking-[0.16em] text-slate-400">Product</span>
          <input
            list="product-options"
            value={product}
            onChange={(e) => {
              const nextProduct = e.target.value;
              setProduct(nextProduct);
              const nextName = techCatalog.find((x) => x.vendor === vendor && x.product === nextProduct)?.name ?? "";
              setName(nextName);
              const nextVersion = techCatalog.find((x) => x.vendor === vendor && x.product === nextProduct)?.versions[0] ?? "";
              setVersion(nextVersion);
            }}
            className="rounded-md border border-slate-700 bg-slate-950 px-3 py-2"
            placeholder="Search product"
            required
          />
          </label>
          <label className="space-y-1">
            <span className="text-xs uppercase tracking-[0.16em] text-slate-400">Stack Name</span>
          <input
            list="name-options"
            value={name}
            onChange={(e) => setName(e.target.value)}
            className="rounded-md border border-slate-700 bg-slate-950 px-3 py-2"
            placeholder="Select stack type"
            required
          />
          </label>
          <label className="space-y-1">
            <span className="text-xs uppercase tracking-[0.16em] text-slate-400">Version</span>
          <input
            list="version-options"
            value={version}
            onChange={(e) => setVersion(e.target.value)}
            className="rounded-md border border-slate-700 bg-slate-950 px-3 py-2"
            placeholder="Select version"
          />
          </label>
          <datalist id="vendor-options">
            {catalogVendors.map((item) => (
              <option key={item} value={item} />
            ))}
          </datalist>
          <datalist id="product-options">
            {productOptions.map((item) => (
              <option key={item} value={item} />
            ))}
          </datalist>
          <datalist id="name-options">
            {nameOptions.map((item) => (
              <option key={item} value={item} />
            ))}
          </datalist>
          <datalist id="version-options">
            {versionOptions.map((item) => (
              <option key={item} value={item} />
            ))}
          </datalist>
          <div className="md:col-span-2">
            <Button type="submit">Add Tech Stack Item</Button>
            <p className="mt-2 text-xs text-slate-400">
              Values are selected from our maintained product catalog to keep matching accurate.
            </p>
          </div>
        </form>
      </Card>
      <Card title="Configured Items">
        <ul className="space-y-3">
          {techStacks.data?.map((item) => (
            <li
              key={item.id}
              className="flex items-center justify-between rounded-md border border-slate-700 px-3 py-2 text-sm"
            >
              <span>
                {item.name} - {item.vendor} {item.product} {item.version ?? ""}
              </span>
              <Button variant="danger" onClick={() => deleteTechStack.mutate(item.id)}>
                Remove
              </Button>
            </li>
          ))}
        </ul>
      </Card>
    </div>
  );
}
