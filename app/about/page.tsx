import { Header } from "@/components/layout/header"
import { Footer } from "@/components/layout/footer"
import Image from "next/image"
import { Users, Award, Truck, HeartHandshake } from "lucide-react"

export default function AboutPage() {
  return (
    <div className="min-h-screen flex flex-col">
      <Header />
      <main className="flex-1">
        {/* Hero */}
        <section className="bg-accent py-16">
          <div className="container mx-auto px-4 text-center">
            <h1 className="font-serif text-4xl md:text-5xl font-bold mb-4">About ShopEase</h1>
            <p className="text-lg text-muted-foreground max-w-2xl mx-auto">
              Your trusted destination for premium products at unbeatable prices. We are committed to delivering quality
              and exceptional customer service.
            </p>
          </div>
        </section>

        {/* Story */}
        <section className="py-16">
          <div className="container mx-auto px-4">
            <div className="grid lg:grid-cols-2 gap-12 items-center">
              <div>
                <h2 className="font-serif text-3xl font-bold mb-4">Our Story</h2>
                <p className="text-muted-foreground mb-4 leading-relaxed">
                  Founded in 2020, ShopEase started with a simple mission: make premium products accessible to everyone.
                  What began as a small online store has grown into a trusted marketplace serving thousands of customers
                  nationwide.
                </p>
                <p className="text-muted-foreground mb-4 leading-relaxed">
                  We carefully curate our product selection, partnering with trusted brands and manufacturers to ensure
                  every item meets our high standards for quality and value.
                </p>
                <p className="text-muted-foreground leading-relaxed">
                  Today, we continue to expand our offerings while maintaining our commitment to customer satisfaction
                  and competitive pricing.
                </p>
              </div>
              <div className="relative aspect-square rounded-2xl overflow-hidden">
                <Image src="/modern-warehouse-with-packages.jpg" alt="Our warehouse" fill className="object-cover" />
              </div>
            </div>
          </div>
        </section>

        {/* Values */}
        <section className="py-16 bg-muted/30">
          <div className="container mx-auto px-4">
            <h2 className="font-serif text-3xl font-bold text-center mb-12">Our Values</h2>
            <div className="grid md:grid-cols-2 lg:grid-cols-4 gap-8">
              {[
                {
                  icon: Users,
                  title: "Customer First",
                  description:
                    "Your satisfaction is our top priority. We go above and beyond to ensure a great experience.",
                },
                {
                  icon: Award,
                  title: "Quality Products",
                  description: "We carefully select every product to ensure it meets our high standards.",
                },
                {
                  icon: Truck,
                  title: "Fast Delivery",
                  description: "Quick and reliable shipping to get your orders to you as soon as possible.",
                },
                {
                  icon: HeartHandshake,
                  title: "Trust & Integrity",
                  description: "We build lasting relationships through honest business practices.",
                },
              ].map((value, index) => (
                <div key={index} className="text-center">
                  <div className="h-14 w-14 rounded-full bg-primary/10 flex items-center justify-center mx-auto mb-4">
                    <value.icon className="h-7 w-7 text-primary" />
                  </div>
                  <h3 className="font-semibold text-lg mb-2">{value.title}</h3>
                  <p className="text-muted-foreground text-sm">{value.description}</p>
                </div>
              ))}
            </div>
          </div>
        </section>

        {/* Stats */}
        <section className="py-16">
          <div className="container mx-auto px-4">
            <div className="grid grid-cols-2 lg:grid-cols-4 gap-8 text-center">
              {[
                { number: "50K+", label: "Happy Customers" },
                { number: "10K+", label: "Products" },
                { number: "500+", label: "Brands" },
                { number: "4.9", label: "Average Rating" },
              ].map((stat, index) => (
                <div key={index}>
                  <p className="font-serif text-4xl font-bold text-primary mb-1">{stat.number}</p>
                  <p className="text-muted-foreground">{stat.label}</p>
                </div>
              ))}
            </div>
          </div>
        </section>
      </main>
      <Footer />
    </div>
  )
}
