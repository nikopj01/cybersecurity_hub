export type TechCatalogItem = {
  name: string;
  vendor: string;
  product: string;
  versions: string[];
};

export const techCatalog: TechCatalogItem[] = [
  { name: "Perimeter Firewall", vendor: "Palo Alto Networks", product: "PAN-OS", versions: ["10.2", "11.0", "11.1"] },
  { name: "Endpoint Security", vendor: "Microsoft", product: "Defender for Endpoint", versions: ["MDE"] },
  { name: "Operating System", vendor: "Microsoft", product: "Windows Server", versions: ["2019", "2022"] },
  { name: "Operating System", vendor: "Ubuntu", product: "Ubuntu Server", versions: ["20.04", "22.04", "24.04"] },
  { name: "Virtualization", vendor: "VMware", product: "vCenter Server", versions: ["7.x", "8.x"] },
  { name: "Email Security", vendor: "Proofpoint", product: "Email Protection", versions: ["Cloud"] },
  { name: "Web Application Firewall", vendor: "Cloudflare", product: "WAF", versions: ["Managed"] },
  { name: "Identity Provider", vendor: "Okta", product: "Workforce Identity", versions: ["Cloud"] },
  { name: "EDR", vendor: "CrowdStrike", product: "Falcon", versions: ["Cloud"] },
  { name: "SIEM", vendor: "Splunk", product: "Enterprise Security", versions: ["8.x", "9.x"] },
  { name: "Database", vendor: "PostgreSQL", product: "PostgreSQL", versions: ["14", "15", "16"] },
  { name: "Web Server", vendor: "NGINX", product: "NGINX", versions: ["1.24", "1.26", "1.27"] },
];
